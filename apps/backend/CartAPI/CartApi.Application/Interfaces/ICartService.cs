using CartApi.Application.DTOs;
using CartApi.Domain.Entities;
using eCommerce.SharedLibrary.DTOs;
using eCommerce.SharedLibrary.Responses;

namespace CartApi.Application.Interfaces
{
    public interface ICartService
    {
        Task<Response> CreateAsync(Cart cart);
        Task<CartDTO> CreateGuestCartAsync();
        Task<CartDTO> GetCartByUserIdAsync(int? userId);
        Task<CartDTO> GetCartBySessionIdAsync(string sessionId);
        Task<CartItemDTO> AddItemAsync(int userId, CartItemDTO item);
        Task<bool> UpdateItemAsync(CartItemDTO item);
        Task<bool> RemoveItemAsync(int cartItemId);
        Task<CartItemDTO> AddGuestItemAsync(CartItemDTO item, string? guestCartId);
    }
}