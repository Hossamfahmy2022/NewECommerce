using ECommerce.Domain.Common;

namespace ECommerce.Domain.Orders
{
    public class OrderItem : BaseEntity
    {
        public Guid OrderId { get; set; }
        public Order? Order { get; set; }
        // Snapshot fields
        public Guid ProductVariantId { get; set; }
        public string ProductName { get; set; } = null!;
        public string SKU { get; set; } = null!;
        public decimal PriceAtPurchase { get; set; }
        public int Quantity { get; set; }
    }
}