using ECommerce.Application.Interfaces;
using ECommerce.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentsController : ControllerBase
    {
        private readonly PaymentsManager _manager;
        public PaymentsController(PaymentsManager manager) { _manager = manager; }

        [HttpPost("initiate")]
        [Authorize]
        public async Task<IActionResult> Initiate([FromBody] InitiatePaymentRequest req)
        {
            // In production validate order ownership
            var result = await _manager.InitiatePaymentAsync(req.OrderId, req.Amount, req.Currency ?? "USD", req.Gateway ?? string.Empty);
            return Ok(result);
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook([FromQuery] string provider)
        {
            using var sr = new StreamReader(Request.Body);
            var payload = await sr.ReadToEndAsync();
            // In real provider we'd extract external id from headers/body
            var externalId = Guid.NewGuid().ToString();
            await _manager.HandleWebhookAsync(provider ?? "unknown", externalId, payload);
            return Ok();
        }

        [HttpGet("{orderId}/status")]
        [Authorize]
        public async Task<IActionResult> Status(Guid orderId)
        {
            // Return payment status for order
            var repo = _manager.GetType();
            // For brevity, read from Payment repository via UoW would be better
            return Ok(new { OrderId = orderId, Status = "Pending" });
        }
    }

    public class InitiatePaymentRequest
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public string? Currency { get; set; }
        public string? Gateway { get; set; }
    }
}
