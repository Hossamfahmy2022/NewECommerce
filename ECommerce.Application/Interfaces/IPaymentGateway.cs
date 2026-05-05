namespace ECommerce.Application.Interfaces
{
    public interface IPaymentGateway
    {
        string Name { get; }
        Task<GatewayInitiateResult> InitiateAsync(Guid orderId, decimal amount, string currency, CancellationToken ct = default);
        Task HandleWebhookAsync(string payload, CancellationToken ct = default);
    }

    public class GatewayInitiateResult
    {
        public string RedirectUrl { get; set; } = string.Empty;
        public string ExternalPaymentId { get; set; } = string.Empty;
    }
}