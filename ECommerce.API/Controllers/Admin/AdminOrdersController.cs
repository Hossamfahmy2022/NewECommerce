using ECommerce.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/orders")]
    [Authorize(Roles = "Admin")]
    public class AdminOrdersController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        public AdminOrdersController(IUnitOfWork uow) { _uow = uow; }

        [HttpGet]
        public async Task<IActionResult> List(int page = 1, int pageSize = 20)
        {
            var repo = _uow.Repository<ECommerce.Domain.Orders.Order>();
            var list = await repo.ListAsync();
            var paged = list.Skip((page - 1) * pageSize).Take(pageSize).Select(o => new { o.Id, o.CreatedAt, o.TotalPrice, o.UserId });
            return Ok(paged);
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateStatusRequest req)
        {
            var repo = _uow.Repository<ECommerce.Domain.Orders.Order>();
            var order = await repo.GetByIdAsync(id);
            if (order == null) return NotFound();
            // Orders are immutable after payment; check payment
            order.IsImmutable = req.MakeImmutable;
            repo.Update(order);
            await _uow.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            var repo = _uow.Repository<ECommerce.Domain.Orders.Order>();
            var order = await repo.GetByIdAsync(id);
            if (order == null) return NotFound();
            // implement refund/cancel flow: mark payment refunded if exists
            var paymentRepo = _uow.Repository<ECommerce.Domain.Payments.Payment>();
            var payment = (await paymentRepo.ListAsync(p => ((ECommerce.Domain.Payments.Payment)p).OrderId == order.Id)).FirstOrDefault();
            if (payment != null)
            {
                payment.Status = "Refunded";
                paymentRepo.Update(payment);
            }
            await _uow.SaveChangesAsync();
            return NoContent();
        }

        public class UpdateStatusRequest { public bool MakeImmutable { get; set; } }
    }
}
