using System.ComponentModel.DataAnnotations;

namespace eCommerce.SharedLibrary.DTOs
{
    // public record CartItemDTO(
    //     int Id,
    //     int ProductId,
    //     int? ProductVariantId,
    //     int Quantity,
    //     decimal? Price
    // );
    
    public record CartItemDTO(
        int Id,
        int? CartId, // Allow null, set by backend
        [Required, Range(1, int.MaxValue)] int ProductId,
        int? ProductVariantId,
        [Required, Range(1, int.MaxValue)] int Quantity,
        decimal? Price // Allow null, set by backend
    );

}