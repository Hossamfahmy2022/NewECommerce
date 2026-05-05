using ECommerce.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Data.Configurations
{
    public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.ToTable("ProductVariants", "catalog");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.SKU).IsRequired().HasMaxLength(100);
            builder.HasIndex(x => x.SKU).IsUnique();
            builder.Property(x => x.Price).HasPrecision(18,2);
            builder.HasOne(x => x.Product).WithMany(x => x.Variants).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(x => x.Inventory).WithOne(x => x.ProductVariant).HasForeignKey<ECommerce.Domain.Inventory.Inventory>(x => x.ProductVariantId);
            builder.Property(x => x.RowVersion).IsRowVersion();
        }
    }
}