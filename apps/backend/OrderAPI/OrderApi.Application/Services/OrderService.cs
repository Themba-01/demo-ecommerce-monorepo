using System.Net.Http.Json;
using System.Text.Json;
using eCommerce.SharedLibrary.Logs;
using OrderApi.Application.DTOs;
using OrderApi.Application.Interfaces;
using OrderApi.Applications.DTOs.Conversions;
using Polly.Registry;
using CheckoutApi.Application.DTOs;
using OrderApi.Domain.Entities;
using eCommerce.SharedLibrary.DTOs;

namespace OrderApi.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrder _orderInterface;
        private readonly HttpClient _httpClient;
        private readonly ResiliencePipelineRegistry<string> _pipelineRegistry;

        public OrderService(IOrder orderInterface, HttpClient httpClient, ResiliencePipelineRegistry<string> pipelineRegistry)
        {
            _orderInterface = orderInterface;
            _httpClient = httpClient;
            _pipelineRegistry = pipelineRegistry;
        }

        public async Task<ProductDTO> GetProduct(int productId)
        {
            var productPipeline = _pipelineRegistry.GetPipeline<ProductDTO>("my-retry-pipeline-product");
            return await productPipeline.ExecuteAsync(async token =>
            {
                var response = await _httpClient.GetAsync($"/api/products/{productId}", token);
                if (!response.IsSuccessStatusCode)
                    return null!;
                return await response.Content.ReadFromJsonAsync<ProductDTO>() ?? null!;
            });
        }

        public async Task<AppUserDTO> GetUser(int userId)
        {
            var userPipeline = _pipelineRegistry.GetPipeline<AppUserDTO>("my-retry-pipeline-user");
            return await userPipeline.ExecuteAsync(async token =>
            {
                var response = await _httpClient.GetAsync($"/api/users/{userId}", token);
                if (!response.IsSuccessStatusCode)
                    return null!;
                return await response.Content.ReadFromJsonAsync<AppUserDTO>() ?? null!;
            });
        }

        public async Task<OrderDetailsDTO> GetOrderDetails(int orderId)
        {
            var order = await _orderInterface.FindByIdAsync(orderId);
            if (order != null)
            {
                var productPipeline = _pipelineRegistry.GetPipeline<ProductDTO>("my-retry-pipeline-product");
                var userPipeline = _pipelineRegistry.GetPipeline<AppUserDTO>("my-retry-pipeline-user");

                var items = JsonSerializer.Deserialize<List<OrderItemDTO>>(order.Items) ?? [];
                var shippingAddress = JsonSerializer.Deserialize<AddressDTO>(order.ShippingAddress) ?? new AddressDTO("", "", "", "", "");
                var productDtos = new List<ProductDTO>();
                foreach (var item in items)
                {
                    var product = await productPipeline.ExecuteAsync(async token => await GetProduct(item.ProductId));
                    if (product != null)
                        productDtos.Add(product);
                }
                var appUser = order.ClientId.HasValue
                    ? await userPipeline.ExecuteAsync(async token => await GetUser(order.ClientId.Value))
                    : null;

                return new OrderDetailsDTO(
                    OrderId: order.Id,
                    ClientId: order.ClientId,
                    Email: order.Email,
                    ClientName: appUser?.Name ?? "Guest",
                    ClientAddress: appUser?.Address ?? shippingAddress.Street,
                    ClientTelephoneNumber: appUser?.TelephoneNumber ?? "N/A",
                    Subtotal: order.Subtotal,
                    Tax: order.Tax,
                    ShippingCost: order.ShippingCost,
                    Total: order.Total,
                    Status: order.Status,
                    PaymentStatus: order.PaymentStatus,
                    OrderedDate: order.OrderedDate,
                    ShippingAddress: shippingAddress,
                    Items: items.Select(i =>
                    {
                        var product = productDtos.FirstOrDefault(p => p.Id == i.ProductId);
                        return new OrderItemDetailsDTO(
                            ProductId: i.ProductId,
                            VariantId: i.VariantId,
                            ProductName: product?.Name ?? "Unknown",
                            Quantity: i.Quantity,
                            UnitPrice: i.UnitPrice ?? 0m
                        );
                    }).ToList()
                );
            }

            // HTTP fallback to CheckoutAPI
            var checkoutPipeline = _pipelineRegistry.GetPipeline<CheckoutDTO>("my-retry-pipeline-checkout");
            var checkoutOrder = await checkoutPipeline.ExecuteAsync(async token =>
            {
                var response = await _httpClient.GetAsync($"/api/checkout/{orderId}", token);
                if (!response.IsSuccessStatusCode)
                    return null!;
                return await response.Content.ReadFromJsonAsync<CheckoutDTO>() ?? null!;
            });

            if (checkoutOrder != null)
            {
                var orderEntity = new Order
                {
                    Id = checkoutOrder.Id,
                    ClientId = checkoutOrder.UserId,
                    SessionId = checkoutOrder.SessionId,
                    Email = checkoutOrder.Email,
                    Subtotal = checkoutOrder.Subtotal,
                    Tax = checkoutOrder.Tax,
                    ShippingCost = checkoutOrder.ShippingCost,
                    Total = checkoutOrder.Total,
                    Status = checkoutOrder.Status,
                    PaymentStatus = checkoutOrder.PaymentStatus,
                    OrderedDate = checkoutOrder.CreatedAt,
                    ShippingAddress = JsonSerializer.Serialize(checkoutOrder.ShippingAddress),
                    Items = JsonSerializer.Serialize(checkoutOrder.Items.Select(i => new OrderItemDTO(
                        ProductId: i.ProductId,
                        VariantId: i.ProductVariantId,
                        Quantity: i.Quantity,
                        UnitPrice: i.Price
                    )))
                };
                await _orderInterface.CreateAsync(orderEntity);

                var productPipeline = _pipelineRegistry.GetPipeline<ProductDTO>("my-retry-pipeline-product");
                var userPipeline = _pipelineRegistry.GetPipeline<AppUserDTO>("my-retry-pipeline-user");
                var productDtos = new List<ProductDTO>();
                foreach (var item in checkoutOrder.Items)
                {
                    var product = await productPipeline.ExecuteAsync(async token => await GetProduct(item.ProductId));
                    if (product != null)
                        productDtos.Add(product);
                }
                var appUser = checkoutOrder.UserId.HasValue
                    ? await userPipeline.ExecuteAsync(async token => await GetUser(checkoutOrder.UserId.Value))
                    : null;

                return new OrderDetailsDTO(
                    OrderId: checkoutOrder.Id,
                    ClientId: checkoutOrder.UserId,
                    Email: checkoutOrder.Email,
                    ClientName: appUser?.Name ?? "Guest",
                    ClientAddress: appUser?.Address ?? checkoutOrder.ShippingAddress.Street,
                    ClientTelephoneNumber: appUser?.TelephoneNumber ?? "N/A",
                    Subtotal: checkoutOrder.Subtotal,
                    Tax: checkoutOrder.Tax,
                    ShippingCost: checkoutOrder.ShippingCost,
                    Total: checkoutOrder.Total,
                    Status: checkoutOrder.Status,
                    PaymentStatus: checkoutOrder.PaymentStatus,
                    OrderedDate: checkoutOrder.CreatedAt,
                    ShippingAddress: checkoutOrder.ShippingAddress,
                    Items: checkoutOrder.Items.Select(i =>
                    {
                        var product = productDtos.FirstOrDefault(p => p.Id == i.ProductId);
                        return new OrderItemDetailsDTO(
                            ProductId: i.ProductId,
                            VariantId: i.ProductVariantId,
                            ProductName: product?.Name ?? "Unknown",
                            Quantity: i.Quantity,
                            UnitPrice: i.Price
                        );
                    }).ToList()
                );
            }

            return null!;
        }

        public async Task<IEnumerable<OrderDTO>> GetOrdersByClientId(int clientId)
        {
            try
            {
                LogException.LogToFile($"Fetching orders for ClientId: {clientId}");
                var orders = await _orderInterface.GetOrdersAsync(o => o.ClientId == clientId);
                if (!orders.Any())
                {
                    LogException.LogToFile($"No orders found for ClientId: {clientId}");
                    return new List<OrderDTO>();
                }

                var (single, orderDtos) = OrderConversion.FromEntity(null, orders);
                if (orderDtos == null)
                

                {
                    LogException.LogToFile($"Order conversion failed for ClientId: {clientId}");
                    return new List<OrderDTO>();
                }

                LogException.LogToFile($"Converted {orderDtos.Count()} orders for ClientId: {clientId}");
                return orderDtos;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                LogException.LogToFile($"Error fetching orders for ClientId: {clientId}, Message: {ex.Message}");
                return new List<OrderDTO>();
            }
        }
    }
}