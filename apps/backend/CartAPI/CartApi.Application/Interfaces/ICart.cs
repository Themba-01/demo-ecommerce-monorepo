using System.Linq.Expressions;
using System.Threading.Tasks;
using CartApi.Domain.Entities;
using eCommerce.SharedLibrary.Interface;
using eCommerce.SharedLibrary.Responses;

namespace CartApi.Application.Interfaces
{
    public interface ICart : IGenericInterface<Cart>
    {
        Task<Cart?> GetCartByUserIdAsync(int? userId);
        Task<Cart?> GetBySessionIdAsync(string sessionId);
        Task<CartItem> AddItemAsync(CartItem item);
        Task<bool> UpdateItemAsync(CartItem item);
        Task<bool> RemoveItemAsync(int cartItemId);
    }
}