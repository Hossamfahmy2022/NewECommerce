using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Orders;
using ECommerce.Domain.Payments;
using DomainOrder = ECommerce.Domain.Orders.Order;
using DomainPayment = ECommerce.Domain.Payments.Payment;

namespace ECommerce.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _uow;
        public OrderService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<List<OrderDto>> GetByUserAsync(Guid userId, CancellationToken ct = default)
        {
            var repo = _uow.Repository<DomainOrder>();
            var list = await repo.ListAsync(o => o.UserId == userId);
            var payments = _uow.Repository<DomainPayment>();
            var result = new List<OrderDto>();
            foreach (var o in list)
            {
                var items = o.Items.Select(i => new OrderItemDto
                {
                    Id = i.Id,
                    ProductVariantId = i.ProductVariantId,
                    ProductName = i.ProductName,
                    SKU = i.SKU,
                    PriceAtPurchase = i.PriceAtPurchase,
                    Quantity = i.Quantity
                }).ToList();
                var payment = (await payments.ListAsync(p => p.OrderId == o.Id)).FirstOrDefault();
                result.Add(new OrderDto { Id = o.Id, CreatedAt = o.CreatedAt, TotalPrice = o.TotalPrice, Items = items, PaymentStatus = payment?.Status ?? "Unknown" });
            }
            return result;
        }

        public async Task<OrderDto?> GetByIdAsync(Guid orderId, Guid userId, CancellationToken ct = default)
        {
            var repo = _uow.Repository<DomainOrder>();
            var orders = await repo.ListAsync(o => o.Id == orderId && o.UserId == userId);
            var order = orders.FirstOrDefault();
            if (order == null) return null;
            var items = order.Items.Select(i => new OrderItemDto
            {
                Id = i.Id,
                ProductVariantId = i.ProductVariantId,
                ProductName = i.ProductName,
                SKU = i.SKU,
                PriceAtPurchase = i.PriceAtPurchase,
                Quantity = i.Quantity
            }).ToList();
            var payment = (await _uow.Repository<DomainPayment>().ListAsync(p => p.OrderId == order.Id)).FirstOrDefault();
            return new OrderDto { Id = order.Id, CreatedAt = order.CreatedAt, TotalPrice = order.TotalPrice, Items = items, PaymentStatus = payment?.Status ?? "Unknown" };
        }
    }
}