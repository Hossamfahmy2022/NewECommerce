using ECommerce.Application.Interfaces;
using ECommerce.Domain.Promotions;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Services
{
    public class CouponService : ICouponService
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<CouponService> _logger;
        public CouponService(IUnitOfWork uow, ILogger<CouponService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public async Task CreateAsync(CreateCouponDto dto, CancellationToken ct = default)
        {
            var repo = _uow.Repository<Coupon>();
            var c = new Coupon { Code = dto.Code, Amount = dto.Amount, ExpiresAt = dto.ExpiresAt, UsageLimitPerUser = dto.UsageLimitPerUser, Type = dto.Type == "Percentage" ? CouponType.Percentage : CouponType.Fixed };
            await repo.AddAsync(c);
            await _uow.SaveChangesAsync(ct);
        }

        public async Task<CouponApplyResult> ApplyCouponAsync(Guid userId, string code, decimal orderAmount, CancellationToken ct = default)
        {
            var repo = _uow.Repository<Coupon>();
            var list = await repo.ListAsync(c => ((Coupon)c).Code == code);
            var coupon = list.FirstOrDefault();
            if (coupon == null) return new CouponApplyResult { Applied = false, Message = "Coupon not found" };
            if (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value < DateTimeOffset.UtcNow) return new CouponApplyResult { Applied = false, Message = "Coupon expired" };
            decimal discount = 0;
            if (coupon.Type == CouponType.Fixed) discount = coupon.Amount;
            else discount = Math.Round(orderAmount * (coupon.Amount / 100M), 2);
            return new CouponApplyResult { Applied = true, DiscountAmount = discount };
        }

        public async Task<bool> ValidateAsync(Guid userId, string code, CancellationToken ct = default)
        {
            var repo = _uow.Repository<Coupon>();
            var list = await repo.ListAsync(c => ((Coupon)c).Code == code);
            var coupon = list.FirstOrDefault();
            if (coupon == null) return false;
            if (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value < DateTimeOffset.UtcNow) return false;
            return true;
        }
    }
}
