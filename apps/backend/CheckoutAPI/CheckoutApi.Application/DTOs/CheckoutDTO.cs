using eCommerce.SharedLibrary.DTOs;


namespace CheckoutApi.Application.DTOs
{
    public record CheckoutDTO(
        int Id,
        int? UserId,
        string? SessionId,
        string Email,
        decimal Subtotal,
        decimal Tax,
        decimal ShippingCost,
        decimal Total,
        string Status,
        string PaymentStatus,
        int ShippingAddressId,
        DateTime CreatedAt,
        AddressDTO ShippingAddress,
        List<CartItemDTO> Items
    );

   
}