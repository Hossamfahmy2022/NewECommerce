using ECommerce.Application.Interfaces;
using ECommerce.Domain.Inventory;

namespace ECommerce.Application.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IUnitOfWork _uow;
        public InventoryService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<int> GetQuantityAsync(Guid productVariantId, CancellationToken ct = default)
        {
            var repo = _uow.Repository<Inventory>();
            var list = await repo.ListAsync(i => ((Inventory)i).ProductVariantId == productVariantId);
            var inv = list.FirstOrDefault();
            return inv?.Quantity ?? 0;
        }

        public async Task AdjustAsync(Guid productVariantId, int delta, CancellationToken ct = default)
        {
            var repo = _uow.Repository<Inventory>();
            var inventory = (await repo.ListAsync(i => ((Inventory)i).ProductVariantId == productVariantId)).FirstOrDefault();
            if (inventory == null) throw new InvalidOperationException("Inventory not found");
            inventory.Quantity += delta;
            repo.Update(inventory);
            await _uow.SaveChangesAsync(ct);
        }
    }
}