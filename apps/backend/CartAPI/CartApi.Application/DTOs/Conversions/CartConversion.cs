using CartApi.Domain.Entities;
using eCommerce.SharedLibrary.DTOs;

namespace CartApi.Application.DTOs.Conversions
{
    public static class CartConversion
    {
        public static Cart ToEntity(CartDTO dto) => new()
        {
            Id = dto.Id,
            UserId = dto.UserId,
            CreatedAt = dto.CreatedAt,
            UpdatedAt = dto.UpdatedAt,
            SessionId = dto.SessionId,
            Items = dto.Items?.Select(i => new CartItem
            {
                Id = i.Id,
                CartId = i.CartId ?? 0, // Use 0 as fallback; backend should set valid CartId
                ProductId = i.ProductId,
                ProductVariantId = i.ProductVariantId,
                Quantity = i.Quantity,
                Price = i.Price ?? 0m // Use 0 as fallback; backend should set valid Price
            }).ToList() ?? new List<CartItem>()
        };

        public static (CartDTO?, IEnumerable<CartDTO>?) FromEntity(Cart? cart, IEnumerable<Cart>? carts)
        {
            if (cart != null)
            {
                var singleCart = new CartDTO(
                    cart.Id,
                    cart.UserId,
                    cart.CreatedAt,
                    cart.UpdatedAt,
                    cart.Items.Select(i => new CartItemDTO(
                        i.Id,
                        i.CartId,
                        i.ProductId,
                        i.ProductVariantId,
                        i.Quantity,
                        i.Price
                    )).ToList(),
                    cart.SessionId
                );
                return (singleCart, null);
            }

            if (carts != null && carts.Any())
            {
                var cartList = carts.Select(c => new CartDTO(
                    c.Id,
                    c.UserId,
                    c.CreatedAt,
                    c.UpdatedAt,
                    c.Items.Select(i => new CartItemDTO(
                        i.Id,
                        i.CartId,
                        i.ProductId,
                        i.ProductVariantId,
                        i.Quantity,
                        i.Price
                    )).ToList(),
                    c.SessionId
                )).ToList();
                return (null, cartList);
            }

            return (null, null);
        }

        public static CartDTO ToDto(Cart cart) => new(
            cart.Id,
            cart.UserId,
            cart.CreatedAt,
            cart.UpdatedAt,
            cart.Items.Select(i => new CartItemDTO(
                i.Id,
                i.CartId,
                i.ProductId,
                i.ProductVariantId,
                i.Quantity,
                i.Price
            )).ToList(),
            cart.SessionId
        );
    }
}