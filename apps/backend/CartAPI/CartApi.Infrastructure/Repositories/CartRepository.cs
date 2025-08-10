using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using eCommerce.SharedLibrary.Logs;
using eCommerce.SharedLibrary.Responses;
using CartApi.Application.Interfaces;
using CartApi.Domain.Entities;
using CartApi.Infrastructure.Data;

namespace CartApi.Infrastructure.Repositories
{
    public class CartRepository(CartDbContext context) : ICart
    {
        public async Task<Response> CreateAsync(Cart entity)
        {
            try
            {
                entity.CreatedAt = DateTime.UtcNow;
                entity.UpdatedAt = DateTime.UtcNow;
                if (string.IsNullOrEmpty(entity.SessionId))
                    entity.SessionId = Guid.NewGuid().ToString();
                var cart = context.Carts.Add(entity).Entity;
                await context.SaveChangesAsync();
                return new Response(true, "Cart created successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error occurred while creating cart");
            }
        }

        public async Task<Response> DeleteAsync(Cart entity)
        {
            try
            {
                var cart = await FindByIdAsync(entity.Id);
                if (cart == null) return new Response(false, "Cart not found");
                context.Carts.Remove(cart);
                await context.SaveChangesAsync();
                return new Response(true, "Cart deleted successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error occurred while deleting cart");
            }
        }

        public async Task<Response> UpdateAsync(Cart entity)
        {
            try
            {
                entity.UpdatedAt = DateTime.UtcNow;
                context.Carts.Update(entity);
                var rowsAffected = await context.SaveChangesAsync();
                return rowsAffected > 0
                    ? new Response(true, "Cart updated successfully")
                    : new Response(false, "Failed to update cart");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error occurred while updating cart");
            }
        }

        public async Task<Cart?> FindByIdAsync(int id)
        {
            try
            {
                var cart = await context.Carts
                    .Include(c => c.Items) // Only include CartItems
                    .FirstOrDefaultAsync(c => c.Id == id);
                return cart;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception($"Error retrieving cart with id {id}");
            }
        }

        public async Task<IEnumerable<Cart>> GetAllAsync()
        {
            try
            {
                var carts = await context.Carts
                    .Include(c => c.Items) // Only include CartItems
                    .AsNoTracking()
                    .ToListAsync();
                return carts ?? new List<Cart>();
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred while retrieving carts");
            }
        }

        public async Task<Cart?> GetByAsync(Expression<Func<Cart, bool>> predicate)
        {
            try
            {
                var cart = await context.Carts
                    .Include(c => c.Items) // Only include CartItems
                    .FirstOrDefaultAsync(predicate);
                return cart;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred while retrieving cart");
            }
        }

        public async Task<Cart?> GetCartByUserIdAsync(int? userId)
        {
            try
            {
                var cart = await context.Carts
                    .Include(c => c.Items) // Only include CartItems
                    .FirstOrDefaultAsync(c => c.UserId == userId);
                return cart;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred while retrieving cart by user ID");
            }
        }

        public async Task<Cart?> GetBySessionIdAsync(string sessionId)
        {
            try
            {
                if (string.IsNullOrEmpty(sessionId))
                {
                    LogException.LogExceptions(new Exception("SessionId is required"));
                    return null;
                }

                var cart = await context.Carts
                    .Include(c => c.Items) // Only include CartItems
                    .FirstOrDefaultAsync(c => c.SessionId == sessionId);
                return cart;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception($"Error retrieving cart with sessionId {sessionId}");
            }
        }

        public async Task<CartItem> AddItemAsync(CartItem item)
        {
            try
            {
                var existingItem = await context.CartItems
                    .FirstOrDefaultAsync(i => i.CartId == item.CartId && i.ProductId == item.ProductId && i.ProductVariantId == item.ProductVariantId);
                
                if (existingItem != null)
                {
                    existingItem.Quantity += item.Quantity;
                    existingItem.Price = item.Price;
                    context.CartItems.Update(existingItem);
                }
                else
                {
                    context.CartItems.Add(item);
                }

                var cart = await context.Carts.FindAsync(item.CartId);
                if (cart != null)
                    cart.UpdatedAt = DateTime.UtcNow;

                await context.SaveChangesAsync();
                return existingItem ?? item;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred while adding item to cart");
            }
        }

        public async Task<bool> UpdateItemAsync(CartItem item)
        {
            try
            {
                var existingItem = await context.CartItems.FindAsync(item.Id);
                if (existingItem == null) return false;

                existingItem.Quantity = item.Quantity;
                existingItem.Price = item.Price;
                context.CartItems.Update(existingItem);

                var cart = await context.Carts.FindAsync(item.CartId);
                if (cart != null)
                    cart.UpdatedAt = DateTime.UtcNow;

                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred while updating cart item");
            }
        }

        public async Task<bool> RemoveItemAsync(int cartItemId)
        {
            try
            {
                var item = await context.CartItems.FindAsync(cartItemId);
                if (item == null) return false;

                context.CartItems.Remove(item);
                var cart = await context.Carts.FindAsync(item.CartId);
                if (cart != null)
                    cart.UpdatedAt = DateTime.UtcNow;

                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error occurred while removing cart item");
            }
        }
    }
}