using ECommerce.Application.DTOs;

namespace ECommerce.Application.Interfaces
{
    public interface ICouponService
    {
        Task<CouponApplyResult> ApplyCouponAsync(Guid userId, string code, decimal orderAmount, CancellationToken ct = default);
        Task<bool> ValidateAsync(Guid userId, string code, CancellationToken ct = default);
        Task CreateAsync(CreateCouponDto dto, CancellationToken ct = default);
    }

    public class CouponApplyResult
    {
        public bool Applied { get; set; }
        public decimal DiscountAmount { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class CreateCouponDto
    {
        public string Code { get; set; } = string.Empty;
        public string Type { get; set; } = "Fixed";
        public decimal Amount { get; set; }
        public DateTimeOffset? ExpiresAt { get; set; }
        public int? UsageLimitPerUser { get; set; }
    }
}