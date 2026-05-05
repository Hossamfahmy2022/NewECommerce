using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Application.Interfaces;
using ECommerce.Application.DTOs;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/orders")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orders;
        public OrdersController(IOrderService orders) { _orders = orders; }

        private Guid GetUserId() => Guid.Parse(User.FindFirst("sub")!.Value);

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var userId = GetUserId();
            var list = await _orders.GetByUserAsync(userId);
            return Ok(list);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var userId = GetUserId();
            var ord = await _orders.GetByIdAsync(id, userId);
            if (ord == null) return NotFound();
            return Ok(ord);
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            // For now, delegate to admin flow via service or mark refund; users can request cancel
            // Implementation would queue refund request; for demo, return accepted
            return Accepted(new { Message = "Cancel requested" });
        }

        [HttpPost("{id}/return")]
        public async Task<IActionResult> Return(Guid id)
        {
            return Accepted(new { Message = "Return requested" });
        }

        [HttpGet("{id}/tracking")]
        public async Task<IActionResult> Tracking(Guid id)
        {
            // Fetch shipment
            var repo = _orders.GetType();
            return Ok(new { Tracking = "Not available" });
        }
    }
}