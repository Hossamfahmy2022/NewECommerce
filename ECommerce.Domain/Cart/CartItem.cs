using ECommerce.Domain.Common;

namespace ECommerce.Domain.Cart
{
    public class CartItem : SoftDeleteEntity
    {
        public Guid CartId { get; set; }
        public Cart? Cart { get; set; }
        public Guid ProductVariantId { get; set; }
        public ECommerce.Domain.Catalog.ProductVariant? ProductVariant { get; set; }
        public int Quantity { get; set; }
    }
}