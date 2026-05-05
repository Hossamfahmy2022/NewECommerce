using ECommerce.Domain.Common;

namespace ECommerce.Domain.Payments
{
    public class PaymentWebhookLog : BaseEntity
    {
        public string Provider { get; set; } = string.Empty;
        public string ExternalId { get; set; } = string.Empty;
        public string Payload { get; set; } = string.Empty;
        public DateTimeOffset ReceivedAt { get; set; } = DateTimeOffset.UtcNow;
    }
}