using System.ComponentModel.DataAnnotations;

namespace OrderApi.Application.DTOs
{
    

    public record OrderItemDTO(
        int ProductId,
        int? VariantId,
        int Quantity,
        decimal? UnitPrice
    );
}