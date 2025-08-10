using System.ComponentModel.DataAnnotations;
using eCommerce.SharedLibrary.DTOs;

namespace CartApi.Application.DTOs
{
    public record CartDTO(
        int Id,
        int? UserId,
        [Required] DateTime CreatedAt,
        [Required] DateTime UpdatedAt,
        List<CartItemDTO> Items,
        string? SessionId
    );
}