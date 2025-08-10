namespace ProductApi.Domain.Entities
{
    public class ProductAttribute
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string Key { get; set; } = null!;
        public string Value { get; set; } = null!;
        public Product Product { get; set; } = null!;
    }
}