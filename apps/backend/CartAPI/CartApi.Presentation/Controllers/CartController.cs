using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eCommerce.SharedLibrary.Responses;
using CartApi.Application.Services;
using CartApi.Application.DTOs;
using CartApi.Application.Interfaces;
using eCommerce.SharedLibrary.DTOs;

namespace CartApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Response>> CreateCart()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var cart = new CartApi.Domain.Entities.Cart { UserId = userId, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow };
            var response = await _cartService.CreateAsync(cart);
            return response.Flag ? Ok(response) : BadRequest(response);
        }

        [HttpPost("guest")]
        [AllowAnonymous]
        public async Task<ActionResult<CartDTO>> CreateGuestCart()
        {
            var cart = await _cartService.CreateGuestCartAsync();
            if (cart == null) return BadRequest("Failed to create guest cart");
            return Ok(cart);
        }

        [HttpGet]
        [Authorize]
        public async Task<ActionResult<CartDTO>> GetCart()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null) return NotFound("Cart not found");
            return Ok(cart);
        }

        [HttpGet("user/{userId}")]
        [Authorize]
        public async Task<ActionResult<CartDTO>> GetMostRecentCartByUserId(int userId)
        {
            var cart = await _cartService.GetCartByUserIdAsync(userId);
            if (cart == null) return NotFound("Cart not found");
            return Ok(cart);
        }

        [HttpGet("guest")]
        [AllowAnonymous]
        public async Task<ActionResult<CartDTO>> GetGuestCart([FromQuery] string sessionId)
        {
            if (string.IsNullOrEmpty(sessionId))
            {
                return BadRequest("SessionId is required");
            }
            var cart = await _cartService.GetCartBySessionIdAsync(sessionId);
            if (cart == null)
            {
                return NotFound("Guest cart not found");
            }
            return Ok(cart);
        }

        [HttpPost("items")]
        [Authorize]
        public async Task<ActionResult<CartItemDTO>> AddItem([FromBody] CartItemDTO itemDto)
        {
            if (!ModelState.IsValid) return BadRequest("Invalid item data");
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var addedItem = await _cartService.AddItemAsync(userId, itemDto);
            return Ok(addedItem);
        }

        [HttpPut("items/{id}")]
        [Authorize]
        public async Task<ActionResult<Response>> UpdateItem(int id, [FromBody] CartItemDTO itemDto)
        {
            if (!ModelState.IsValid || id != itemDto.Id) return BadRequest("Invalid item data");
            var success = await _cartService.UpdateItemAsync(itemDto);
            return success ? Ok(new Response(true, "Item updated")) : BadRequest(new Response(false, "Failed to update item"));
        }

        [HttpDelete("items/{id}")]
        [Authorize]
        public async Task<ActionResult<Response>> RemoveItem(int id)
        {
            var success = await _cartService.RemoveItemAsync(id);
            return success ? Ok(new Response(true, "Item removed")) : BadRequest(new Response(false, "Failed to remove item"));
        }

        [HttpPost("guest/items")]
        [AllowAnonymous]
        public async Task<ActionResult<CartDTO>> AddGuestItem([FromBody] CartItemDTO itemDto, [FromQuery] string? sessionId)
        {
            if (!ModelState.IsValid) return BadRequest("Invalid item data");
            var cart = await _cartService.AddGuestItemAsync(itemDto, sessionId);
            if (cart == null) return BadRequest("Failed to add item to guest cart");
            return Ok(cart);
        }
    }
}