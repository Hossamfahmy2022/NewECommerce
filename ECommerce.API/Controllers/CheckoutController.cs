using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/checkout")]
    [Authorize]
    public class CheckoutController : ControllerBase
    {
        private readonly ICheckoutService _svc;
        public CheckoutController(ICheckoutService svc) { _svc = svc; }

        private Guid GetUserId() => Guid.Parse(User.FindFirst("sub")!.Value);

        [HttpPost]
        public async Task<IActionResult> Post()
        {
            var userId = GetUserId();
            var orderId = await _svc.CheckoutAsync(userId);
            return Ok(new { OrderId = orderId });
        }
    }
}