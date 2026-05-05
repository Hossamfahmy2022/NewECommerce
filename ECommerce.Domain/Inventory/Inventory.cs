using ECommerce.Domain.Common;

namespace ECommerce.Domain.Inventory
{
    public class Inventory : SoftDeleteEntity
    {
        public Guid ProductVariantId { get; set; }
        public ECommerce.Domain.Catalog.ProductVariant? ProductVariant { get; set; }
        public int Quantity { get; set; }
    }
}