using ECommerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Data.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders", "orders");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.TotalPrice).HasPrecision(18,2);
            builder.HasMany(x => x.Items).WithOne(x => x.Order).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Payment).WithOne(x => x.Order).HasForeignKey<ECommerce.Domain.Payments.Payment>(x => x.OrderId);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}