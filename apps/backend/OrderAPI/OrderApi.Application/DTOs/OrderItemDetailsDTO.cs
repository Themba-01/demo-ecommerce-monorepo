using System.ComponentModel.DataAnnotations;

namespace OrderApi.Application.DTOs
{
    

    public record OrderItemDetailsDTO(
        int ProductId,
        int? VariantId,
        string ProductName,
        int Quantity,
        decimal? UnitPrice
    );
}