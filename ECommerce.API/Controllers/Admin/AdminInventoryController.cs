using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Application.Interfaces;

namespace ECommerce.API.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/inventory")]
    [Authorize(Roles = "Admin")]
    public class AdminInventoryController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        public AdminInventoryController(IUnitOfWork uow) { _uow = uow; }

        [HttpGet("low-stock")]
        public async Task<IActionResult> LowStock(int threshold = 10)
        {
            var repo = _uow.Repository<ECommerce.Domain.Inventory.Inventory>();
            var list = await repo.ListAsync(i => ((ECommerce.Domain.Inventory.Inventory)i).Quantity <= threshold);
            var result = list.Select(i => new { i.Id, i.ProductVariantId, i.Quantity });
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStock(Guid id, [FromBody] UpdateStockRequest req)
        {
            var repo = _uow.Repository<ECommerce.Domain.Inventory.Inventory>();
            var inv = await repo.GetByIdAsync(id);
            if (inv == null) return NotFound();
            inv.Quantity = req.Quantity;
            repo.Update(inv);
            await _uow.SaveChangesAsync();
            return NoContent();
        }

        public class UpdateStockRequest { public int Quantity { get; set; } }
    }
}
