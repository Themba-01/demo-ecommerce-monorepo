using System.ComponentModel.DataAnnotations;
using eCommerce.SharedLibrary.DTOs;

namespace OrderApi.Application.DTOs
{
    public record OrderDetailsDTO(
        [Required] int OrderId,
        [Required] int? ClientId,
        [Required, EmailAddress] string Email,
        [Required] string ClientName,
        [Required] string ClientAddress,
        [Required] string ClientTelephoneNumber,
        [Required] decimal Subtotal,
        [Required] decimal Tax,
        [Required] decimal ShippingCost,
        [Required] decimal Total,
        [Required] string Status,
        [Required] string PaymentStatus,
        [Required] DateTime OrderedDate,
        AddressDTO ShippingAddress,
        List<OrderItemDetailsDTO> Items
    );

    
}