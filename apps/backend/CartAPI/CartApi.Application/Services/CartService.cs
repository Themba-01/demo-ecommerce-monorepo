using System;
using System.Threading.Tasks;
using System.Net.Http.Json;
using eCommerce.SharedLibrary.Logs;
using eCommerce.SharedLibrary.Responses;
using CartApi.Application.DTOs;
using CartApi.Application.Interfaces;
using CartApi.Domain.Entities;
using Polly;
using Polly.Registry;
using eCommerce.SharedLibrary.DTOs;

namespace CartApi.Application.Services
{
    public class CartService : ICartService
    {
        private readonly ICart _cartRepository;
        private readonly HttpClient _httpClient;
        private readonly ResiliencePipelineRegistry<string> _pipelineRegistry;

        public CartService(ICart cartRepository, HttpClient httpClient, ResiliencePipelineRegistry<string> pipelineRegistry)
        {
            _cartRepository = cartRepository;
            _httpClient = httpClient;
            _pipelineRegistry = pipelineRegistry;
        }

        public async Task<Response> CreateAsync(Cart cart)
        {
            try
            {
                return await _cartRepository.CreateAsync(cart);
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error creating cart");
            }
        }

        public async Task<CartDTO> CreateGuestCartAsync()
        {
            try
            {
                var cart = new Cart
                {
                    SessionId = Guid.NewGuid().ToString(),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                await _cartRepository.CreateAsync(cart);
                return CartApi.Application.DTOs.Conversions.CartConversion.ToDto(cart);
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return null!;
            }
        }

        public async Task<CartDTO> GetCartByUserIdAsync(int? userId)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            return cart != null ? CartApi.Application.DTOs.Conversions.CartConversion.ToDto(cart) : null!;
        }

        public async Task<CartDTO> GetCartBySessionIdAsync(string sessionId)
        {
            var cart = await _cartRepository.GetBySessionIdAsync(sessionId);
            return cart != null ? CartApi.Application.DTOs.Conversions.CartConversion.ToDto(cart) : null!;
        }

        public async Task<CartItemDTO> AddItemAsync(int userId, CartItemDTO itemDto)
        {
            var productPipeline = _pipelineRegistry.GetPipeline<ProductDTO>("my-retry-pipeline-product");

            // Validate product and variant
            var product = await productPipeline.ExecuteAsync(async token =>
            {
                var response = await _httpClient.GetAsync($"api/products/{itemDto.ProductId}", token);
                if (!response.IsSuccessStatusCode)
                    throw new Exception("Product not found");
                return await response.Content.ReadFromJsonAsync<ProductDTO>();
            });

            if (itemDto.ProductVariantId.HasValue)
            {
                if (product?.Variants?.Any(v => v.Id == itemDto.ProductVariantId) != true)
                    throw new Exception("Product variant not found");
            }

            // Set price from ProductAPI
            var price = itemDto.ProductVariantId.HasValue
                ? product?.Variants?.First(v => v.Id == itemDto.ProductVariantId)?.Price ?? product.Price
                : product?.Price ?? 0;

            // Get or create cart
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
            {
                cart = new Cart { UserId = userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
                await _cartRepository.CreateAsync(cart);
            }

            var item = new CartItem
            {
                CartId = cart.Id, // Use cart.Id, ignore itemDto.CartId
                ProductId = itemDto.ProductId,
                ProductVariantId = itemDto.ProductVariantId,
                Quantity = itemDto.Quantity,
                Price = price // Use price from ProductApi
            };

            var addedItem = await _cartRepository.AddItemAsync(item);
            return new CartItemDTO(addedItem.Id, addedItem.CartId, addedItem.ProductId, addedItem.ProductVariantId, addedItem.Quantity, addedItem.Price);
        }

        public async Task<CartItemDTO> AddGuestItemAsync(CartItemDTO itemDto, string? guestCartId)
        {
            var productPipeline = _pipelineRegistry.GetPipeline<ProductDTO>("my-retry-pipeline-product");

            // Validate product and variant
            var product = await productPipeline.ExecuteAsync(async token =>
            {
                var response = await _httpClient.GetAsync($"api/products/{itemDto.ProductId}", token);
                if (!response.IsSuccessStatusCode)
                    throw new Exception("Product not found");
                return await response.Content.ReadFromJsonAsync<ProductDTO>();
            });

            if (itemDto.ProductVariantId.HasValue)
            {
                if (product?.Variants?.Any(v => v.Id == itemDto.ProductVariantId) != true)
                    throw new Exception("Product variant not found");
            }

            // Set price from ProductAPI
            var price = itemDto.ProductVariantId.HasValue
                ? product?.Variants?.First(v => v.Id == itemDto.ProductVariantId)?.Price ?? product.Price
                : product?.Price ?? 0;

            // Get or create cart
            Cart? cart = string.IsNullOrEmpty(guestCartId)
                ? null
                : await _cartRepository.GetBySessionIdAsync(guestCartId);
            if (cart == null)
            {
                cart = new Cart { CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, SessionId = Guid.NewGuid().ToString() };
                await _cartRepository.CreateAsync(cart);
            }

            var item = new CartItem
            {
                CartId = cart.Id,
                ProductId = itemDto.ProductId,
                ProductVariantId = itemDto.ProductVariantId,
                Quantity = itemDto.Quantity,
                Price = price
            };

            var addedItem = await _cartRepository.AddItemAsync(item);
            return new CartItemDTO(addedItem.Id, addedItem.CartId, addedItem.ProductId, addedItem.ProductVariantId, addedItem.Quantity, addedItem.Price);
        }

        public async Task<bool> UpdateItemAsync(CartItemDTO itemDto)
        {
            var productPipeline = _pipelineRegistry.GetPipeline<ProductDTO>("my-retry-pipeline-product");

            // Validate product and variant
            var product = await productPipeline.ExecuteAsync(async token =>
            {
                var response = await _httpClient.GetAsync($"api/products/{itemDto.ProductId}", token);
                if (!response.IsSuccessStatusCode)
                    throw new Exception("Product not found");
                return await response.Content.ReadFromJsonAsync<ProductDTO>();
            });

            if (itemDto.ProductVariantId.HasValue)
            {
                if (product?.Variants?.Any(v => v.Id == itemDto.ProductVariantId) != true)
                    throw new Exception("Product variant not found");
            }

            var price = itemDto.ProductVariantId.HasValue
                ? product?.Variants?.First(v => v.Id == itemDto.ProductVariantId)?.Price ?? product.Price
                : product?.Price ?? 0;

            if (!itemDto.CartId.HasValue)
                throw new Exception("CartId is required for updating an item");

            // Validate CartId
            var cart = await _cartRepository.FindByIdAsync(itemDto.CartId.Value);
            if (cart == null)
                throw new Exception("Cart not found");

            var item = new CartItem
            {
                Id = itemDto.Id,
                CartId = itemDto.CartId.Value, // Use validated CartId
                ProductId = itemDto.ProductId,
                ProductVariantId = itemDto.ProductVariantId,
                Quantity = itemDto.Quantity,
                Price = price // Use price from ProductApi
            };

            return await _cartRepository.UpdateItemAsync(item);
        }

        public async Task<bool> RemoveItemAsync(int cartItemId)
        {
            return await _cartRepository.RemoveItemAsync(cartItemId);
        }
    }
}