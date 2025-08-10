using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CheckoutApi.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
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
        public int? ShippingAddressId { get; set; }
        public Address? ShippingAddress { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }
}