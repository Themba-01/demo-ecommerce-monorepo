namespace ProductApi.Domain.Entities
{
    public class Product
    {
        public int Id { get; set;}
        public string Name { get; set;} = string.Empty;
        public decimal Price { get; set;}
        public int Quantity { get; set;}
        public string? Image { get; set; } 
        public bool IsFeatured { get; set; }
        public int CategoryId { get; set; } 
        public Category? Category { get; set; }
        public int Version { get; set; }
        public List<ProductVariant> Variants { get; set; } = new();
        public List<ProductImage> Images { get; set; } = new();
        public List<ProductAttribute> Attributes { get; set; } = new();
    }
}