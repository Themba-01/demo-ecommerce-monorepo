using System.ComponentModel.DataAnnotations;

namespace eCommerce.SharedLibrary.DTOs
{
    // public record ProductDTO(
    //     int Id,
    //     string Name,
    //     decimal Price,
    //     int Quantity,
    //     List<ProductVariantDTO>? Variants = null
    // );

    // public record ProductVariantDTO(
    //     int Id,
    //     int ProductId,
    //     string Name,
    //     decimal Price,
    //     int StockQuantity
    // );

    public record ProductDTO

        (int Id,
        [Required] string Name,
        [Required, Range(1, int.MaxValue)] int Quantity,
        [Required, DataType(DataType.Currency)] decimal Price,
        string? Image, // Optional image URL
        bool IsFeatured,
        int CategoryId,
        int Version,
        List<ProductVariantDTO> Variants,
        List<ProductImageDTO> Images,
        List<ProductAttributeDTO> Attributes)
        {
        public CategoryDTO? Category { get; init; } // Added
        };

        public record ProductImageDTO(
        int Id,
        int ProductId,
        string ImageUrl,
        bool IsPrimary
        );

        public record ProductAttributeDTO(
        int Id,
        int ProductId,
        string Key,
        string Value
        );

        public record CategoryDTO(
        int Id,
        [Required] string Name,
        string? Description
        );

        public record ProductVariantDTO(
        int Id,
        int ProductId,
        string Size,
        string? Color,
        int StockQuantity,
        decimal? Price
        );
}