using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/shipping")]
    public class ShippingController : ControllerBase
    {
        private readonly IShippingService _svc;
        public ShippingController(IShippingService svc) { _svc = svc; }

        [HttpGet("methods")]
        public async Task<IActionResult> Methods([FromQuery] string region)
        {
            var methods = await _svc.GetMethodsAsync(region ?? "");
            return Ok(methods);
        }

        [HttpPost("calculate")]
        public async Task<IActionResult> Calculate([FromBody] CalculateShippingRequest req)
        {
            var cost = await _svc.CalculateAsync(req);
            return Ok(cost);
        }

        [HttpPost("../orders/{id}/ship")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ShipOrder(Guid id, [FromBody] ShipOrderRequest req)
        {
            await _svc.ShipOrderAsync(id, req);
            return NoContent();
        }
    }
}
