using ECommerce.Application.DTOs;

namespace ECommerce.Application.Interfaces
{
    public interface ICartService
    {
        Task<CartDto?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
        Task AddItemAsync(Guid userId, AddCartItemDto dto, CancellationToken ct = default);
        Task RemoveItemAsync(Guid userId, Guid cartItemId, CancellationToken ct = default);
    }
}