using System;
using System.Net.Http.Json;
using System.Threading.Tasks;
using eCommerce.SharedLibrary.Logs;
using eCommerce.SharedLibrary.Responses;
using eCommerce.SharedLibrary.Events;
using DomainAddress = CheckoutApi.Domain.Entities.Address;
using CheckoutApi.Application.Interfaces;
using CheckoutApi.Application.DTOs;
using CheckoutApi.Application.DTOs.Conversions;
using CartApi.Application.DTOs;
using Polly.Registry;
using Stripe;
using Microsoft.Extensions.Configuration;
using CheckoutApi.Domain.Entities;
using eCommerce.SharedLibrary.DTOs;
using Confluent.Kafka;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace CheckoutApi.Application.Services
{
    public class CheckoutService
    {
        private readonly ICheckout _checkoutRepository;
        private readonly IProducer<Null, string> _kafkaProducer;
        private readonly HttpClient _httpClient;
        private readonly ResiliencePipelineRegistry<string> _pipelineRegistry;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly string _stripeSecretKey;
        private readonly string _kafkaTopic;

        public CheckoutService(
            ICheckout checkoutRepository,
            IProducer<Null, string> kafkaProducer,
            HttpClient httpClient,
            ResiliencePipelineRegistry<string> pipelineRegistry,
            IHttpContextAccessor httpContextAccessor,
            IConfiguration config)
        {
            _checkoutRepository = checkoutRepository;
            _kafkaProducer = kafkaProducer;
            _httpClient = httpClient;
            _pipelineRegistry = pipelineRegistry;
            _httpContextAccessor = httpContextAccessor;
            _stripeSecretKey = config["StripeSecretKey"] ?? throw new Exception("StripeSecretKey not configured");
            _kafkaTopic = config["Kafka:Topic"] ?? throw new Exception("Kafka topic not configured");
            _httpClient.BaseAddress = new Uri(config["ApiGateway:BaseAddress"] ?? "http://localhost:5100");
        }

        public async Task<CheckoutDTO?> CreateCheckoutAsync(int? userId, string? sessionId, CreateCheckoutDTO checkoutDto)
        {
            if (string.IsNullOrEmpty(checkoutDto.Email))
                throw new Exception("Email is required");

            var authHeader = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            if (string.IsNullOrEmpty(authHeader))
                throw new Exception("Authorization header missing");

            var cartPipeline = _pipelineRegistry.GetPipeline<CartDTO?>("my-retry-pipeline-cart");
            CartDTO? cart;
            try
            {
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authHeader.Replace("Bearer ", ""));
                
                if (userId.HasValue)
                {
                    if (string.IsNullOrEmpty(sessionId))
                    {
                        cart = await cartPipeline.ExecuteAsync(async token =>
                        {
                            var response = await _httpClient.GetAsync($"/api/cart/user/{userId}", token);
                            if (!response.IsSuccessStatusCode)
                                throw new Exception($"Failed to fetch cart for user: {response.StatusCode}");
                            return await response.Content.ReadFromJsonAsync<CartDTO?>();
                        }, default);
                    }
                    else
                    {
                        cart = await cartPipeline.ExecuteAsync(async token =>
                        {
                            var response = await _httpClient.GetAsync($"/api/cart?userId={userId}&sessionId={sessionId}", token);
                            if (!response.IsSuccessStatusCode)
                                throw new Exception($"Cart not found: {response.StatusCode}");
                            return await response.Content.ReadFromJsonAsync<CartDTO?>();
                        }, default);
                    }
                }
                else
                {
                    if (string.IsNullOrEmpty(sessionId))
                        throw new Exception("SessionId required for guest");
                    cart = await cartPipeline.ExecuteAsync(async token =>
                    {
                        var response = await _httpClient.GetAsync($"/api/cart/guest?sessionId={sessionId}", token);
                        if (!response.IsSuccessStatusCode)
                            throw new Exception($"Guest cart not found: {response.StatusCode}");
                        return await response.Content.ReadFromJsonAsync<CartDTO?>();
                    }, default);
                }
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error fetching cart: " + ex.Message);
            }

            if (cart?.Items == null || !cart.Items.Any())
                throw new Exception("Cart is empty");

            var productPipeline = _pipelineRegistry.GetPipeline<ProductDTO?>("my-retry-pipeline-product");
            foreach (var item in cart.Items)
            {
                if (item.Price == null)
                    throw new Exception($"Invalid price for cart item ID {item.Id}");

                var product = await productPipeline.ExecuteAsync(async token =>
                {
                    var response = await _httpClient.GetAsync($"/api/products/{item.ProductId}", token);
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Product not found");
                    return await response.Content.ReadFromJsonAsync<ProductDTO?>();
                }, default);

                if (item.ProductVariantId.HasValue)
                {
                    var variant = product?.Variants?.FirstOrDefault(v => v.Id == item.ProductVariantId);
                    if (variant == null)
                        throw new Exception($"Variant ID {item.ProductVariantId} not found for product ID {item.ProductId}");
                    if (variant.StockQuantity < item.Quantity)
                        throw new Exception($"Insufficient stock for variant ID {item.ProductVariantId}: Available {variant.StockQuantity}, Requested {item.Quantity}");
                    if (variant.Price != item.Price)
                        throw new Exception($"Price mismatch for variant ID {item.ProductVariantId}: Cart {item.Price}, Variant {variant.Price}");
                }
            }

            var subtotal = cart.Items.Sum(i => i.Price!.Value * i.Quantity);
            var tax = subtotal * 0.1m;
            var shipping = 5m;
            var total = subtotal + tax + shipping;

            var address = new DomainAddress
            {
                Street = checkoutDto.ShippingAddress.Street,
                City = checkoutDto.ShippingAddress.City,
                State = checkoutDto.ShippingAddress.State,
                PostalCode = checkoutDto.ShippingAddress.PostalCode,
                Country = checkoutDto.ShippingAddress.Country,
                CreatedAt = DateTime.UtcNow
            };

            var order = new Order
            {
                UserId = userId,
                SessionId = sessionId,
                Email = checkoutDto.Email,
                Subtotal = subtotal,
                Tax = tax,
                ShippingCost = shipping,
                Total = total,
                Status = "Pending",
                PaymentStatus = "Pending",
                ShippingAddress = address,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                var createResponse = await _checkoutRepository.CreateAsync(order);
                if (!createResponse.Flag)
                    throw new Exception("Failed to create order");

                var stockPipeline = _pipelineRegistry.GetPipeline<bool>("my-retry-pipeline-stock");
                foreach (var item in cart.Items)
                {
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = item.ProductId,
                        VariantId = item.ProductVariantId,
                        Quantity = item.Quantity,
                        UnitPrice = item.Price!.Value
                    };
                    var itemResponse = await _checkoutRepository.AddOrderItemAsync(orderItem);
                    if (!itemResponse.Flag)
                        throw new Exception("Failed to add order item");

                    _httpClient.DefaultRequestHeaders.Authorization = 
                        new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authHeader.Replace("Bearer ", ""));
                    await stockPipeline.ExecuteAsync(async token =>
                    {
                        var endpoint = item.ProductVariantId.HasValue
                            ? $"/api/product-variants/{item.ProductVariantId}/stock"
                            : $"/api/products/{item.ProductId}/stock";
                        var response = await _httpClient.PutAsJsonAsync(endpoint, new { quantity = item.Quantity }, token);
                        if (!response.IsSuccessStatusCode)
                            throw new Exception("Failed to update stock");
                        return true;
                    }, default);
                    _httpClient.DefaultRequestHeaders.Authorization = null;
                }

                StripeConfiguration.ApiKey = _stripeSecretKey;
                var chargeService = new ChargeService();
                var chargeOptions = new ChargeCreateOptions
                {
                    Amount = (long)(total * 100),
                    Currency = "usd",
                    Source = checkoutDto.PaymentDetails.StripeToken,
                    Description = $"Order {order.Id} for {checkoutDto.Email}"
                };
                var charge = await chargeService.CreateAsync(chargeOptions);

                if (charge.Status != "succeeded")
                    throw new Exception($"Payment failed: {charge.FailureMessage}");

                var payment = new Payment
                {
                    OrderId = order.Id,
                    Amount = total,
                    PaymentMethod = "CreditCard",
                    TransactionId = charge.Id,
                    Status = "Completed",
                    CreatedAt = DateTime.UtcNow
                };
                var paymentResponse = await _checkoutRepository.AddPaymentAsync(payment);
                if (!paymentResponse.Flag)
                    throw new Exception("Failed to save payment");

                order.PaymentStatus = "Completed";
                order.Status = "Confirmed";
                var updateResponse = await _checkoutRepository.UpdateAsync(order);
                if (!updateResponse.Flag)
                    throw new Exception("Failed to update order status");

                var orderEvent = new OrderCreatedEvent
                {
                    OrderId = order.Id,
                    UserId = order.UserId,
                    SessionId = order.SessionId,
                    Email = order.Email,
                    Subtotal = order.Subtotal,
                    Tax = order.Tax,
                    ShippingCost = order.ShippingCost,
                    Total = order.Total,
                    Status = order.Status,
                    PaymentStatus = order.PaymentStatus,
                    CreatedAt = order.CreatedAt,
                    ShippingAddress = new AddressDTO(
                        Street: order.ShippingAddress?.Street ?? string.Empty,
                        City: order.ShippingAddress?.City ?? string.Empty,
                        State: order.ShippingAddress?.State ?? string.Empty,
                        PostalCode: order.ShippingAddress?.PostalCode ?? string.Empty,
                        Country: order.ShippingAddress?.Country ?? string.Empty
                    ),
                    Items = order.Items.Select(i => new OrderCreatedEvent.OrderItemDTO(
                        ProductId: i.ProductId,
                        VariantId: i.VariantId,
                        Quantity: i.Quantity,
                        UnitPrice: i.UnitPrice
                    )).ToList()
                };

                var message = JsonSerializer.Serialize(orderEvent);
                await _kafkaProducer.ProduceAsync(_kafkaTopic, new Message<Null, string> { Value = message });
                _kafkaProducer.Flush(TimeSpan.FromSeconds(10));

                _httpClient.DefaultRequestHeaders.Authorization = 
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authHeader.Replace("Bearer ", ""));
                foreach (var item in cart.Items)
                {
                    await stockPipeline.ExecuteAsync(async token =>
                    {
                        var response = await _httpClient.DeleteAsync($"/api/cart/items/{item.Id}", token);
                        if (!response.IsSuccessStatusCode)
                            throw new Exception("Failed to clear cart item");
                        return true;
                    }, default);
                }
                _httpClient.DefaultRequestHeaders.Authorization = null;

                return CheckoutConversion.ToDto(order);
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error creating order: " + ex.Message);
            }
        }

        public async Task<CheckoutDTO?> GetCheckoutByIdAsync(int id)
        {
            try
            {
                var order = await _checkoutRepository.FindByIdAsync(id);
                return order != null ? CheckoutConversion.ToDto(order) : null;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error retrieving order: " + ex.Message);
            }
        }
    }
}