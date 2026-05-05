using ECommerce.Domain.Common;

namespace ECommerce.Domain.Shipping
{
    public class Shipment : AuditableEntity
    {
        public Guid OrderId { get; set; }
        public string Carrier { get; set; } = string.Empty;
        public string TrackingNumber { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTimeOffset? ShippedAt { get; set; }
    }
}