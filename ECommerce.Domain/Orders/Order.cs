using ECommerce.Domain.Common;
using System.Collections.Generic;

namespace ECommerce.Domain.Orders
{
    public class Order : AuditableEntity
    {
        public Guid UserId { get; set; }
        public ECommerce.Domain.Identity.User? User { get; set; }
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal TotalPrice { get; set; }
        public Guid? PaymentId { get; set; }
        public ECommerce.Domain.Payments.Payment? Payment { get; set; }
        public bool IsImmutable { get; set; } = true;
    }
}