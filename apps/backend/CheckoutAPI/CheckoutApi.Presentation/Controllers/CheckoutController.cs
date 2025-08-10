using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using eCommerce.SharedLibrary.Responses;
using CheckoutApi.Application.Services;
using CheckoutApi.Application.DTOs;

namespace CheckoutApi.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CheckoutController(CheckoutService checkoutService) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<CheckoutDTO>> CreateCheckout([FromBody] CreateCheckoutDTO checkoutDto)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var order = await checkoutService.CreateCheckoutAsync(userId, null, checkoutDto);
            return Ok(order);
        }

        [HttpPost("guest")]
        [AllowAnonymous]
        public async Task<ActionResult<CheckoutDTO>> CreateGuestCheckout([FromBody] CreateCheckoutDTO checkoutDto, [FromQuery] string? sessionId)
        {
            if (string.IsNullOrEmpty(sessionId))
                return BadRequest(new Response(false, "SessionId is required for guest checkout"));
            var order = await checkoutService.CreateCheckoutAsync(null, sessionId, checkoutDto);
            return Ok(order);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CheckoutDTO>> GetCheckout(int id)
        {
            var order = await checkoutService.GetCheckoutByIdAsync(id);
            return Ok(order);
        }
    }
}