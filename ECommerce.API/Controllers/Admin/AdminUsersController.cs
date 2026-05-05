using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Application.Interfaces;

namespace ECommerce.API.Controllers.Admin
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IUnitOfWork _uow;
        public AdminUsersController(IUnitOfWork uow) { _uow = uow; }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var repo = _uow.Repository<ECommerce.Domain.Identity.User>();
            var list = await repo.ListAsync();
            var res = list.Select(u => new { u.Id, u.Email, u.FullName, u.Role, u.IsBlocked });
            return Ok(res);
        }

        [HttpPut("{id}/block")]
        public async Task<IActionResult> Block(Guid id)
        {
            var repo = _uow.Repository<ECommerce.Domain.Identity.User>();
            var u = await repo.GetByIdAsync(id);
            if (u == null) return NotFound();
            u.IsBlocked = true;
            repo.Update(u);
            await _uow.SaveChangesAsync();
            return NoContent();
        }

        [HttpPut("{id}/unblock")]
        public async Task<IActionResult> Unblock(Guid id)
        {
            var repo = _uow.Repository<ECommerce.Domain.Identity.User>();
            var u = await repo.GetByIdAsync(id);
            if (u == null) return NotFound();
            u.IsBlocked = false;
            repo.Update(u);
            await _uow.SaveChangesAsync();
            return NoContent();
        }
    }
}
