namespace ECommerce.Application.Interfaces
{
    public interface ICheckoutService
    {
        Task<Guid> CheckoutAsync(Guid userId, CancellationToken ct = default);
    }
}