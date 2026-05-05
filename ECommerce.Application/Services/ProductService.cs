using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Catalog;

namespace ECommerce.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _uow;
        public ProductService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<ProductDto>> GetAllAsync(CancellationToken ct = default)
        {
            var repo = _uow.Repository<Product>();
            var items = await repo.ListAsync();
            return items.Select(p => new ProductDto { Id = p.Id, Name = p.Name, Description = p.Description }).ToList();
        }

        public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var repo = _uow.Repository<Product>();
            var p = await repo.GetByIdAsync(id);
            if (p == null) return null;
            return new ProductDto { Id = p.Id, Name = p.Name, Description = p.Description };
        }
    }
}