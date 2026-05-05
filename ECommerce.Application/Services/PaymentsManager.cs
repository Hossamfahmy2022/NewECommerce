using ECommerce.Application.Interfaces;
using ECommerce.Domain.Payments;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using DomainPayment = ECommerce.Domain.Payments.Payment;

namespace ECommerce.Application.Services
{
    public class PaymentsManager
    {
        private readonly IEnumerable<IPaymentGateway> _gateways;
        private readonly IUnitOfWork _uow;
        private readonly ILogger<PaymentsManager> _logger;
        public PaymentsManager(IEnumerable<IPaymentGateway> gateways, IUnitOfWork uow, ILogger<PaymentsManager> logger)
        {
            _gateways = gateways;
            _uow = uow;
            _logger = logger;
        }

        public IPaymentGateway? GetGateway(string name) => _gateways.FirstOrDefault(g => g.Name == name);

        public async Task<GatewayInitiateResult> InitiatePaymentAsync(Guid orderId, decimal amount, string currency, string gatewayName, CancellationToken ct = default)
        {
            var gateway = GetGateway(gatewayName) ?? _gateways.First();
            // Create or update Payment record as Pending
            var paymentRepo = _uow.Repository<DomainPayment>();
            var existing = (await paymentRepo.ListAsync(p => p.OrderId == orderId)).FirstOrDefault();
            if (existing == null)
            {
                var p = new DomainPayment { OrderId = orderId, Amount = amount, Currency = currency, Status = "Pending" };
                await paymentRepo.AddAsync(p);
                await _uow.SaveChangesAsync(ct);
            }
            var result = await gateway.InitiateAsync(orderId, amount, currency, ct);
            return result;
        }

        public async Task HandleWebhookAsync(string provider, string externalId, string payload, CancellationToken ct = default)
        {
            // idempotency check
            var logRepo = _uow.Repository<PaymentWebhookLog>();
            var exists = (await logRepo.ListAsync(l => l.ExternalId == externalId && l.Provider == provider)).FirstOrDefault();
            if (exists != null) return; // already handled
            await logRepo.AddAsync(new PaymentWebhookLog { ExternalId = externalId, Provider = provider, Payload = payload });
            await _uow.SaveChangesAsync(ct);
            // Normally parse payload and update Payment status
            _logger.LogInformation("Handled webhook {Provider} {ExternalId}", provider, externalId);
        }
    }
}