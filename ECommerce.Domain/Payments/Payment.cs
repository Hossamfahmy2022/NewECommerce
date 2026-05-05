using ECommerce.Domain.Common;

namespace ECommerce.Domain.Payments
{
    public class Payment : AuditableEntity
    {
        public Guid OrderId { get; set; }
        public Orders.Order? Order { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";
        public string Status { get; set; } = "Pending";
    }
}