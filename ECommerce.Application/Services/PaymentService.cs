using ECommerce.Application.Interfaces;
using ECommerce.Domain.Payments;
using Microsoft.Extensions.Logging;
using DomainPayment = ECommerce.Domain.Payments.Payment;

namespace ECommerce.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<PaymentService> _logger;
        public PaymentService(IUnitOfWork uow, ILogger<PaymentService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public async Task ProcessPaymentAsync(Guid orderId, CancellationToken ct = default)
        {
            // Simulate processing: mark payment as Completed
            var repo = _uow.Repository<DomainPayment>();
            var payments = await repo.ListAsync(p => p.OrderId == orderId);
            var payment = payments.FirstOrDefault();
            if (payment == null) throw new InvalidOperationException("Payment not found");
            payment.Status = "Completed";
            repo.Update(payment);
            await _uow.SaveChangesAsync(ct);
            _logger.LogInformation("Payment {PaymentId} for Order {OrderId} completed", payment.Id, orderId);
        }

        public async Task UpdatePaymentStatusAsync(Guid paymentId, string status, CancellationToken ct = default)
        {
            var repo = _uow.Repository<DomainPayment>();
            var p = await repo.GetByIdAsync(paymentId);
            if (p == null) throw new InvalidOperationException("Payment not found");
            p.Status = status;
            repo.Update(p);
            await _uow.SaveChangesAsync(ct);
        }
    }
}