using ECommerce.Application.Interfaces;
using ECommerce.Domain.Cart;
using ECommerce.Domain.Catalog;
using ECommerce.Domain.Inventory;
using ECommerce.Domain.Orders;
using ECommerce.Domain.Payments;
using Microsoft.EntityFrameworkCore.Storage;
using DomainPayment = ECommerce.Domain.Payments.Payment;

namespace ECommerce.Application.Services
{
    public class CheckoutService : ICheckoutService
    {
        private readonly IUnitOfWork _uow;
        public CheckoutService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Guid> CheckoutAsync(Guid userId, CancellationToken ct = default)
        {
            // Load cart
            var cartRepo = _uow.Repository<Cart>();
            var carts = await cartRepo.ListAsync(c => c.UserId == userId);
            var cart = carts.FirstOrDefault();
            if (cart == null || !cart.Items.Any()) throw new InvalidOperationException("Cart is empty");

            using var tx = await _uow.BeginTransactionAsync();
            try
            {
                // Load product variants and inventories
                var variantRepo = _uow.Repository<ProductVariant>();
                var inventoryRepo = _uow.Repository<Inventory>();

                // Validate inventory
                foreach (var item in cart.Items)
                {
                    var variant = await variantRepo.GetByIdAsync(item.ProductVariantId);
                    if (variant == null) throw new InvalidOperationException("Product variant not found");
                    var inventory = (await inventoryRepo.ListAsync(i => i.ProductVariantId == variant.Id)).FirstOrDefault();
                    if (inventory == null || inventory.Quantity < item.Quantity) throw new InvalidOperationException($"Insufficient inventory for SKU {variant.SKU}");
                }

                // Reduce inventory
                foreach (var item in cart.Items)
                {
                    var inventory = (await inventoryRepo.ListAsync(i => i.ProductVariantId == item.ProductVariantId)).First();
                    inventory.Quantity -= item.Quantity;
                    inventoryRepo.Update(inventory);
                }

                // Create order
                var order = new Order { UserId = userId, TotalPrice = 0M };
                var orderRepo = _uow.Repository<Order>();
                await orderRepo.AddAsync(order);

                decimal total = 0M;
                var orderItemRepo = _uow.Repository<OrderItem>();
                foreach (var item in cart.Items)
                {
                    var variant = await variantRepo.GetByIdAsync(item.ProductVariantId);
                    var product = variant!.Product!;
                    var orderItem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductVariantId = variant.Id,
                        ProductName = product.Name,
                        SKU = variant.SKU,
                        PriceAtPurchase = variant.Price,
                        Quantity = item.Quantity
                    };
                    await orderItemRepo.AddAsync(orderItem);
                    total += variant.Price * item.Quantity;
                }
                order.TotalPrice = total;
                orderRepo.Update(order);

                // Create payment pending
                var payment = new DomainPayment { OrderId = order.Id, Amount = total, Status = "Pending", Currency = "USD" };
                var paymentRepo = _uow.Repository<DomainPayment>();
                await paymentRepo.AddAsync(payment);

                // Persist
                await _uow.SaveChangesAsync(ct);
                await tx.CommitAsync(ct);

                // Clear cart
                var cartItemRepo = _uow.Repository<CartItem>();
                foreach (var item in cart.Items.ToList())
                {
                    cartItemRepo.Remove(item);
                }
                await _uow.SaveChangesAsync(ct);

                return order.Id;
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
    }
}