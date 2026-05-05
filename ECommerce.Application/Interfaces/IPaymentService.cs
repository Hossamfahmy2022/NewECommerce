namespace ECommerce.Application.Interfaces
{
    public interface IPaymentService
    {
        Task ProcessPaymentAsync(Guid orderId, CancellationToken ct = default);
        Task UpdatePaymentStatusAsync(Guid paymentId, string status, CancellationToken ct = default);
    }
}