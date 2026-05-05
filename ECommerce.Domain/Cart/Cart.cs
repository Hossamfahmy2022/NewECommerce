using ECommerce.Domain.Common;

namespace ECommerce.Domain.Cart
{
    public class Cart : SoftDeleteEntity
    {
        public Guid UserId { get; set; }
        public ECommerce.Domain.Identity.User? User { get; set; }
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}