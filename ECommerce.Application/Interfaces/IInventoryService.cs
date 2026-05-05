namespace ECommerce.Application.Interfaces
{
    public interface IInventoryService
    {
        Task<int> GetQuantityAsync(Guid productVariantId, CancellationToken ct = default);
        Task AdjustAsync(Guid productVariantId, int delta, CancellationToken ct = default);
    }
}