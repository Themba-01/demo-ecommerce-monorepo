using System.Text.Json.Serialization;
using eCommerce.SharedLibrary.DTOs;
namespace eCommerce.SharedLibrary.Events
{
    public class OrderCreatedEvent
    {
         [JsonPropertyName("eventType")]
        public string EventType { get; set; } = "OrderCreated";
        public int OrderId { get; set; }
        public int? UserId { get; set; }
        public string? SessionId { get; set; }
        public string Email { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal ShippingCost { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public AddressDTO ShippingAddress { get; set; } = new AddressDTO("", "", "", "", "");
        public List<OrderItemDTO> Items { get; set; } = [];

        // public record AddressDTO(
        //     string Street,
        //     string City,
        //     string State,
        //     string PostalCode,
        //     string Country
        // );

        public record OrderItemDTO(
            int ProductId,
            int? VariantId,
            int Quantity,
            decimal UnitPrice
        );
    }
}