using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/coupons")]
    public class CouponsController : ControllerBase
    {
        private readonly ICouponService _svc;
        public CouponsController(ICouponService svc) { _svc = svc; }

        [HttpPost("apply")]
        [Authorize]
        public async Task<IActionResult> Apply([FromBody] ApplyCouponRequest req)
        {
            var userId = Guid.Parse(User.FindFirst("sub")!.Value);
            var res = await _svc.ApplyCouponAsync(userId, req.Code, req.OrderAmount);
            return Ok(res);
        }

        [HttpPost("validate")]
        [Authorize]
        public async Task<IActionResult> Validate([FromBody] ValidateCouponRequest req)
        {
            var userId = Guid.Parse(User.FindFirst("sub")!.Value);
            var ok = await _svc.ValidateAsync(userId, req.Code);
            return Ok(new { Valid = ok });
        }

        [HttpPost("/api/admin/coupons")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateCouponDto dto)
        {
            await _svc.CreateAsync(dto);
            return NoContent();
        }
    }

    public class ApplyCouponRequest { public string Code { get; set; } = string.Empty; public decimal OrderAmount { get; set; } }
    public class ValidateCouponRequest { public string Code { get; set; } = string.Empty; }
}
