using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using eCommerce.SharedLibrary.Logs;
using eCommerce.SharedLibrary.Responses;
using CheckoutApi.Application.Interfaces;
using CheckoutApi.Domain.Entities;
using CheckoutApi.Infrastructure.Data;

namespace CheckoutApi.Infrastructure.Repositories
{
    public class CheckoutRepository(CheckoutDbContext context) : ICheckout
    {
        public async Task<Response> CreateAsync(Order entity)
        {
            try
            {
                await context.Addresses.AddAsync(entity.ShippingAddress);
                await context.Orders.AddAsync(entity);
                await context.SaveChangesAsync();
                return new Response(true, "Order created successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error creating order");
            }
        }

        public async Task<Response> UpdateAsync(Order entity)
        {
            try
            {
                context.Orders.Update(entity);
                await context.SaveChangesAsync();
                return new Response(true, "Order updated successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error updating order");
            }
        }

        public async Task<Response> DeleteAsync(Order entity)
        {
            try
            {
                context.Orders.Remove(entity);
                await context.SaveChangesAsync();
                return new Response(true, "Order deleted successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error deleting order");
            }
        }

        public async Task<Order?> FindByIdAsync(int id)
        {
            return await context.Orders
                .Include(o => o.ShippingAddress)
                .Include(o => o.Items)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await context.Orders
                .Include(o => o.ShippingAddress)
                .Include(o => o.Items)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Order?> GetByAsync(Expression<Func<Order, bool>> predicate)
        {
            try
            {
                return await context.Orders
                    .Include(o => o.ShippingAddress)
                    .Include(o => o.Items)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(predicate);
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                throw new Exception("Error retrieving order by predicate");
            }
        }

        public async Task<Response> AddOrderItemAsync(OrderItem orderItem)
        {
            try
            {
                await context.OrderItems.AddAsync(orderItem);
                await context.SaveChangesAsync();
                return new Response(true, "Order item added successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error adding order item");
            }
        }

        public async Task<Response> AddPaymentAsync(Payment payment)
        {
            try
            {
                await context.Payments.AddAsync(payment);
                await context.SaveChangesAsync();
                return new Response(true, "Payment added successfully");
            }
            catch (Exception ex)
            {
                LogException.LogExceptions(ex);
                return new Response(false, "Error adding payment");
            }
        }
    }
}