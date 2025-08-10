using eCommerce.SharedLibrary.Responses;
using CheckoutApi.Domain.Entities;
using eCommerce.SharedLibrary.Interface;

namespace CheckoutApi.Application.Interfaces
{
    public interface ICheckout : IGenericInterface<Order>
    {
        
        Task<Response> AddOrderItemAsync(OrderItem orderItem);
        Task<Response> AddPaymentAsync(Payment payment);
    }
}