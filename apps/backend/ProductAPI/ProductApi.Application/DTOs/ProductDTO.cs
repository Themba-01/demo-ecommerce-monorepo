// using System.ComponentModel.DataAnnotations;

// namespace ProductApi.Application.DTOs
// {
//     public record ProductDTO

//         (int Id,
//         [Required] string Name,
//         [Required, Range(1, int.MaxValue)] int Quantity,
//         [Required, DataType(DataType.Currency)] decimal Price,
//         string? Image, // Optional image URL
//         bool IsFeatured,
//         int CategoryId,
//         int Version,
//         List<ProductVariantDTO> Variants,
//         List<ProductImageDTO> Images,
//         List<ProductAttributeDTO> Attributes)
//         {
//         public CategoryDTO? Category { get; init; } // Added
//         };   
// }