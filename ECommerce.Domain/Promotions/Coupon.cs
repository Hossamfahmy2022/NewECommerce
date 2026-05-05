using ECommerce.Domain.Common;

namespace ECommerce.Domain.Promotions
{
    public enum CouponType { Percentage, Fixed }

    public class Coupon : AuditableEntity
    {
        public string Code { get; set; } = string.Empty;
        public CouponType Type { get; set; }
        public decimal Amount { get; set; }
        public DateTimeOffset? ExpiresAt { get; set; }
        public int? UsageLimitPerUser { get; set; }
    }
}