using System.ComponentModel.DataAnnotations;
using eCommerce.SharedLibrary.DTOs;

namespace OrderApi.Application.DTOs
{
    public record OrderDTO(
        int Id,
        int? ClientId,
        string? SessionId,
        [Required, EmailAddress] string Email,
        [Required] decimal Subtotal,
        [Required] decimal Tax,
        [Required] decimal ShippingCost,
        [Required] decimal Total,
        [Required] string Status,
        [Required] string PaymentStatus,
        [Required] DateTime OrderedDate,
        AddressDTO ShippingAddress,
        List<OrderItemDTO> Items,
        int? ProductId = null
    );
}