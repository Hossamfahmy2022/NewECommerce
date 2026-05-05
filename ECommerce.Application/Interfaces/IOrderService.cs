using ECommerce.Application.DTOs;

namespace ECommerce.Application.Interfaces
{
    public interface IOrderService
    {
        Task<List<OrderDto>> GetByUserAsync(Guid userId, CancellationToken ct = default);
        Task<OrderDto?> GetByIdAsync(Guid orderId, Guid userId, CancellationToken ct = default);
    }
}