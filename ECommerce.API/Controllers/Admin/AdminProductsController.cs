using ECommerce.Application.Interfaces;
using ECommerce.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/products")]
    [Authorize(Roles = "Admin")]
    public class AdminProductsController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        public AdminProductsController(IUnitOfWork uow) { _uow = uow; }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductDto dto)
        {
            var repo = _uow.Repository<ECommerce.Domain.Catalog.Product>();
            var p = new ECommerce.Domain.Catalog.Product { Name = dto.Name, Description = dto.Description };
            await repo.AddAsync(p);
            await _uow.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = p.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] ProductDto dto)
        {
            var repo = _uow.Repository<ECommerce.Domain.Catalog.Product>();
            var p = await repo.GetByIdAsync(id);
            if (p == null) return NotFound();
            p.Name = dto.Name;
            p.Description = dto.Description;
            repo.Update(p);
            await _uow.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var repo = _uow.Repository<ECommerce.Domain.Catalog.Product>();
            var p = await repo.GetByIdAsync(id);
            if (p == null) return NotFound();
            repo.Remove(p);
            await _uow.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var repo = _uow.Repository<ECommerce.Domain.Catalog.Product>();
            var p = await repo.GetByIdAsync(id);
            if (p == null) return NotFound();
            return Ok(new ProductDto { Id = p.Id, Name = p.Name, Description = p.Description });
        }
    }
}
