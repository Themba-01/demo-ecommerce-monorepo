using System.Text.Json;
using OrderApi.Application.DTOs;
using OrderApi.Domain.Entities;
using eCommerce.SharedLibrary.Events;
using eCommerce.SharedLibrary.DTOs;

namespace OrderApi.Applications.DTOs.Conversions
{
    public static class OrderConversion
    {
        public static Order ToEntity(OrderDTO order) => new()
        {
            Id = order.Id,
            ClientId = order.ClientId,
            SessionId = order.SessionId,
            Email = order.Email,
            Subtotal = order.Subtotal,
            Tax = order.Tax,
            ShippingCost = order.ShippingCost,
            Total = order.Total,
            Status = order.Status,
            PaymentStatus = order.PaymentStatus,
            OrderedDate = order.OrderedDate,
            ShippingAddress = JsonSerializer.Serialize(order.ShippingAddress),
            Items = JsonSerializer.Serialize(order.Items)
        };

        public static OrderDTO ToDto(Order order)
        {
            var shippingAddress = JsonSerializer.Deserialize<AddressDTO>(order.ShippingAddress) ?? new AddressDTO("", "", "", "", "");
            var items = JsonSerializer.Deserialize<List<OrderItemDTO>>(order.Items) ?? [];
            return new OrderDTO(
                order.Id,
                order.ClientId,
                order.SessionId,
                order.Email,
                order.Subtotal,
                order.Tax,
                order.ShippingCost,
                order.Total,
                order.Status,
                order.PaymentStatus,
                order.OrderedDate,
                shippingAddress,
                items,
                items.FirstOrDefault()?.ProductId
            );
        }

        public static (OrderDTO?, IEnumerable<OrderDTO>?) FromEntity(OrderDTO? order, IEnumerable<Order>? orders)
        {
            if (order != null)
            {
                return (order, null);
            }
            if (orders != null)
            {
                var orderDtos = orders.Select(o => ToDto(o));
                return (null, orderDtos);
            }
            return (null, null);
        }

        public static Order FromEvent(OrderCreatedEvent @event) => new()
        {
            Id = @event.OrderId,
            ClientId = @event.UserId,
            SessionId = @event.SessionId,
            Email = @event.Email,
            Subtotal = @event.Subtotal,
            Tax = @event.Tax,
            ShippingCost = @event.ShippingCost,
            Total = @event.Total,
            Status = @event.Status,
            PaymentStatus = @event.PaymentStatus,
            OrderedDate = @event.CreatedAt,
            ShippingAddress = JsonSerializer.Serialize(@event.ShippingAddress),
            Items = JsonSerializer.Serialize(@event.Items)
        };
    }
}