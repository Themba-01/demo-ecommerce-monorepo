using eCommerce.SharedLibrary.DTOs;
using ProductApi.Domain.Entities;

namespace ProductApi.Application.DTOs.Conversions
{
    public static class ProductConversion
    {
        public static Product ToEntity(ProductDTO product) => new()
        {
            Id = product.Id,
            Name = product.Name,
            Quantity = product.Quantity,
            Price = product.Price,
            Image = product.Image,
            IsFeatured = product.IsFeatured,
            CategoryId = product.CategoryId,
            Version = product.Version, 
            Variants = product.Variants?.Select(v => new ProductVariant
            {
                Id = v.Id,
                ProductId = v.ProductId,
                Size = v.Size,
                Color = v.Color,
                StockQuantity = v.StockQuantity,
                Price = v.Price
            }).ToList() ?? new List<ProductVariant>(),
            Images = product.Images?.Select(i => new ProductImage
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ImageUrl = i.ImageUrl,
                IsPrimary = i.IsPrimary
            }).ToList() ?? new List<ProductImage>(),
            Attributes = product.Attributes?.Select(a => new ProductAttribute
            {
                Id = a.Id,
                ProductId = a.ProductId,
                Key = a.Key,
                Value = a.Value
            }).ToList() ?? new List<ProductAttribute>()
        };

        public static (ProductDTO?, IEnumerable<ProductDTO>?) FromEntity(Product product, IEnumerable<Product>? products)
        {
            if (product != null)
            {
                var singleProduct = new ProductDTO(
                    product.Id,
                    product.Name!,
                    product.Quantity,
                    product.Price,
                    product.Image,
                    product.IsFeatured,
                    product.CategoryId,
                    product.Version,
                    product.Variants.Select(v => new ProductVariantDTO(
                        v.Id, v.ProductId, v.Size, v.Color, v.StockQuantity, v.Price
                    )).ToList(),
                    product.Images.Select(i => new ProductImageDTO(
                        i.Id, i.ProductId, i.ImageUrl, i.IsPrimary
                    )).ToList(),
                    product.Attributes.Select(a => new ProductAttributeDTO(
                        a.Id, a.ProductId, a.Key, a.Value
                    )).ToList()
                )
                {
                    Category = product.Category != null ? new CategoryDTO(
                        product.Category.Id,
                        product.Category.Name,
                        product.Category.Description
                    ) : null
                };
                return (singleProduct, null);
            }

            if (products != null && products.Any())
            {
                var _products = products.Select(p => new ProductDTO(
                    p.Id,
                    p.Name!,
                    p.Quantity,
                    p.Price,
                    p.Image,
                    p.IsFeatured,
                    p.CategoryId,
                    p.Version,
                    p.Variants.Select(v => new ProductVariantDTO(
                        v.Id, v.ProductId, v.Size, v.Color, v.StockQuantity, v.Price
                    )).ToList(),
                    p.Images.Select(i => new ProductImageDTO(
                        i.Id, i.ProductId, i.ImageUrl, i.IsPrimary
                    )).ToList(),
                    p.Attributes.Select(a => new ProductAttributeDTO(
                        a.Id, a.ProductId, a.Key, a.Value
                    )).ToList()
                )
                {
                    Category = p.Category != null ? new CategoryDTO(
                        p.Category.Id,
                        p.Category.Name,
                        p.Category.Description
                    ) : null
                }).ToList();
                return (null, _products);
            }

            return (null, null);
        }
    }
}