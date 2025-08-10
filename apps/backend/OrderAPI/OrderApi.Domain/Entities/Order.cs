using System.ComponentModel.DataAnnotations;

namespace OrderApi.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int ExternalOrderId { get; set; } 
        public int? ClientId { get; set; } // Maps to UserId in CheckoutAPI
        public string? SessionId { get; set; }
        [Required]
        public string Email { get; set; } = string.Empty;
        [Required]
        public decimal Subtotal { get; set; }
        [Required]
        public decimal Tax { get; set; }
        [Required]
        public decimal ShippingCost { get; set; }
        [Required]
        public decimal Total { get; set; }
        [Required]
        public string Status { get; set; } = string.Empty;
        [Required]
        public string PaymentStatus { get; set; } = string.Empty;
        [Required]
        public string ShippingAddress { get; set; } = string.Empty; // JSON
        [Required]
        public string Items { get; set; } = string.Empty; // JSON
        public DateTime OrderedDate { get; set; } = DateTime.UtcNow;
    }
}