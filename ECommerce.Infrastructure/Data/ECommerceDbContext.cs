using ECommerce.Domain.Common;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ECommerce.Infrastructure.Data
{
    public class ECommerceDbContext : DbContext
    {
        public ECommerceDbContext(DbContextOptions<ECommerceDbContext> options) : base(options) { }

        // Catalog
        public DbSet<ECommerce.Domain.Catalog.Category> Categories => Set<ECommerce.Domain.Catalog.Category>();
        public DbSet<ECommerce.Domain.Catalog.Product> Products => Set<ECommerce.Domain.Catalog.Product>();
        public DbSet<ECommerce.Domain.Catalog.ProductVariant> ProductVariants => Set<ECommerce.Domain.Catalog.ProductVariant>();
        // Inventory
        public DbSet<ECommerce.Domain.Inventory.Inventory> Inventories => Set<ECommerce.Domain.Inventory.Inventory>();
        // Identity
        public DbSet<ECommerce.Domain.Identity.User> Users => Set<ECommerce.Domain.Identity.User>();
        // Cart
        public DbSet<ECommerce.Domain.Cart.Cart> Carts => Set<ECommerce.Domain.Cart.Cart>();
        public DbSet<ECommerce.Domain.Cart.CartItem> CartItems => Set<ECommerce.Domain.Cart.CartItem>();
        // Orders
        public DbSet<ECommerce.Domain.Orders.Order> Orders => Set<ECommerce.Domain.Orders.Order>();
        public DbSet<ECommerce.Domain.Orders.OrderItem> OrderItems => Set<ECommerce.Domain.Orders.OrderItem>();
        // Payments
        public DbSet<ECommerce.Domain.Payments.Payment> Payments => Set<ECommerce.Domain.Payments.Payment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply configurations from this assembly
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // Payment webhook log table
            modelBuilder.Entity<ECommerce.Domain.Payments.PaymentWebhookLog>(b =>
            {
                b.ToTable("PaymentWebhookLogs", "payments");
                b.HasKey(x => x.Id);
                b.Property(x => x.ExternalId).IsRequired().HasMaxLength(200);
                b.Property(x => x.Provider).IsRequired().HasMaxLength(100);
            });
            modelBuilder.Entity<ECommerce.Domain.Shipping.Shipment>(b =>
            {
                b.ToTable("Shipments", "shipping");
                b.HasKey(x => x.Id);
                b.Property(x => x.Carrier).HasMaxLength(200);
                b.Property(x => x.TrackingNumber).HasMaxLength(200);
                b.Property(x => x.Status).HasMaxLength(100);
            });
            modelBuilder.Entity<ECommerce.Domain.Promotions.Coupon>(b =>
            {
                b.ToTable("Coupons", "promotions");
                b.HasKey(x => x.Id);
                b.Property(x => x.Code).IsRequired().HasMaxLength(100);
                b.HasIndex(x => x.Code).IsUnique();
                b.Property(x => x.Amount).HasPrecision(18,2);
            });

            // Global soft delete filter for entities implementing ISoftDelete
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var clr = entityType.ClrType;
                if (typeof(ISoftDelete).IsAssignableFrom(clr))
                {
                    var parameter = System.Linq.Expressions.Expression.Parameter(clr, "e");
                    var prop = System.Linq.Expressions.Expression.Property(parameter, nameof(ISoftDelete.IsDeleted));
                    var compare = System.Linq.Expressions.Expression.Equal(prop, System.Linq.Expressions.Expression.Constant(false));
                    var lambda = System.Linq.Expressions.Expression.Lambda(compare, parameter);
                    modelBuilder.Entity(clr).HasQueryFilter(lambda);
                }
            }

            base.OnModelCreating(modelBuilder);
        }
    }
}