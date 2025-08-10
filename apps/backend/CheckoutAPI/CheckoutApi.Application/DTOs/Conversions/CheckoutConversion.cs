using CheckoutApi.Application.DTOs;
using CheckoutApi.Domain.Entities;
using CartApi.Application.DTOs;
using eCommerce.SharedLibrary.DTOs;

namespace CheckoutApi.Application.DTOs.Conversions
{
    public static class CheckoutConversion
    {
        public static CheckoutDTO ToDto(Order order)
        {
            return new CheckoutDTO(
                Id: order.Id,
                UserId: order.UserId,
                SessionId: order.SessionId,
                Email: order.Email ?? string.Empty,
                Subtotal: order.Subtotal,
                Tax: order.Tax,
                ShippingCost: order.ShippingCost,
                Total: order.Total,
                Status: order.Status ?? string.Empty,
                PaymentStatus: order.PaymentStatus ?? string.Empty,
                ShippingAddressId: order.ShippingAddressId ?? 0,
                CreatedAt: order.CreatedAt,
                ShippingAddress: order.ShippingAddress != null
                    ? new AddressDTO(
                        Street: order.ShippingAddress.Street ?? string.Empty,
                        City: order.ShippingAddress.City ?? string.Empty,
                        State: order.ShippingAddress.State ?? string.Empty,
                        PostalCode: order.ShippingAddress.PostalCode ?? string.Empty,
                        Country: order.ShippingAddress.Country ?? string.Empty)
                    : new AddressDTO(string.Empty, string.Empty, string.Empty, string.Empty, string.Empty),
                Items: order.Items?.Select(i => new CartItemDTO(
                    Id: i.Id,
                    CartId: null, // Not needed for checkout
                    ProductId: i.ProductId,
                    ProductVariantId: i.VariantId,
                    Quantity: i.Quantity,
                    Price: i.UnitPrice)).ToList() ?? new List<CartItemDTO>()
            );
        }
    }
}