using ECommerce.Domain.Common;

namespace ECommerce.Domain.Catalog
{
    public class ProductVariant : SoftDeleteEntity
    {
        public string SKU { get; set; } = null!;
        public decimal Price { get; set; }
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }
        public Inventory.Inventory? Inventory { get; set; }
    }
}