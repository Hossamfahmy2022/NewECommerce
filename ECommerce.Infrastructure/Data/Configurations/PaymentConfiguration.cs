using ECommerce.Domain.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Data.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.ToTable("Payments", "payments");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Amount).HasPrecision(18,2);
            builder.Property(x => x.Currency).IsRequired().HasMaxLength(10);
            builder.Property(x => x.Status).IsRequired().HasMaxLength(50);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}