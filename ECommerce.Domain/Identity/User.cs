using ECommerce.Domain.Common;

namespace ECommerce.Domain.Identity
{
    public class User : SoftDeleteEntity
    {
        public string Email { get; set; } = null!;
        public string FullName { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public bool IsBlocked { get; set; } = false;
        public Cart.Cart? Cart { get; set; }
        public ICollection<Orders.Order> Orders { get; set; } = new List<Orders.Order>();
    }
}