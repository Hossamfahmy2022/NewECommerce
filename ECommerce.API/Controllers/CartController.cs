using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/cart")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _svc;
        public CartController(ICartService svc) { _svc = svc; }

        private Guid GetUserId() => Guid.Parse(User.FindFirst("sub")!.Value);

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = GetUserId();
            var cart = await _svc.GetByUserIdAsync(userId);
            if (cart == null) return Ok(new CartDto { UserId = userId });
            return Ok(cart);
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddItem([FromBody] AddCartItemDto dto)
        {
            var userId = GetUserId();
            await _svc.AddItemAsync(userId, dto);
            return NoContent();
        }

        [HttpPut("items/{id}")]
        public async Task<IActionResult> UpdateItem(Guid id, [FromBody] AddCartItemDto dto)
        {
            // For simplicity reuse remove+add logic or extend service; implement update here
            var userId = GetUserId();
            await _svc.RemoveItemAsync(userId, id);
            await _svc.AddItemAsync(userId, dto);
            return NoContent();
        }

        [HttpDelete("clear")]
        public async Task<IActionResult> Clear()
        {
            var userId = GetUserId();
            var cart = await _svc.GetByUserIdAsync(userId);
            if (cart == null) return NoContent();
            foreach (var item in cart.Items)
            {
                await _svc.RemoveItemAsync(userId, item.Id);
            }
            return NoContent();
        }

        [HttpDelete("items/{id}")]
        public async Task<IActionResult> RemoveItem(Guid id)
        {
            var userId = GetUserId();
            await _svc.RemoveItemAsync(userId, id);
            return NoContent();
        }
    }
}