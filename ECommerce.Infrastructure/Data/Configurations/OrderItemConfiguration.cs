using ECommerce.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Data.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems", "orders");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.PriceAtPurchase).HasPrecision(18,2);
            builder.Property(x => x.ProductName).IsRequired().HasMaxLength(300);
            builder.Property(x => x.SKU).IsRequired().HasMaxLength(100);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}