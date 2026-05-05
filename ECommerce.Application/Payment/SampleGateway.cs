using ECommerce.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Payment
{
    public class SampleGateway : IPaymentGateway
    {
        private readonly ILogger<SampleGateway> _logger;
        public string Name => "SampleGateway";
        public SampleGateway(ILogger<SampleGateway> logger)
        {
            _logger = logger;
        }

        public Task HandleWebhookAsync(string payload, CancellationToken ct = default)
        {
            _logger.LogInformation("Received webhook payload: {Payload}", payload);
            // In real impl parse payload and update payment status
            return Task.CompletedTask;
        }

        public Task<GatewayInitiateResult> InitiateAsync(Guid orderId, decimal amount, string currency, CancellationToken ct = default)
        {
            // Simulate returning a redirect URL and external id
            var external = Guid.NewGuid().ToString();
            return Task.FromResult(new GatewayInitiateResult { RedirectUrl = $"https://samplepay.local/pay/{external}", ExternalPaymentId = external });
        }
    }
}