using ECommerce.Application.Interfaces;
using ECommerce.Domain.Shipping;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Services
{
    public class ShippingService : IShippingService
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<ShippingService> _logger;
        public ShippingService(IUnitOfWork uow, ILogger<ShippingService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public Task<List<ShippingMethodDto>> GetMethodsAsync(string region, CancellationToken ct = default)
        {
            // For demonstration return static methods; in prod load per-region config
            var list = new List<ShippingMethodDto>
            {
                new ShippingMethodDto("standard", "Standard Shipping", 5.00m),
                new ShippingMethodDto("express", "Express Shipping", 15.00m)
            };
            return Task.FromResult(list);
        }

        public Task<ShippingCostDto> CalculateAsync(CalculateShippingRequest req, CancellationToken ct = default)
        {
            // Simple calculation: base + weight*0.5
            var basePrice = req.Amount > 100 ? 0 : 5.00m;
            var cost = basePrice + (req.Weight * 0.5m);
            return Task.FromResult(new ShippingCostDto(cost, "USD"));
        }

        public async Task ShipOrderAsync(Guid orderId, ShipOrderRequest req, CancellationToken ct = default)
        {
            var repo = _uow.Repository<Shipment>();
            var shipment = new Shipment { OrderId = orderId, Carrier = req.Carrier, TrackingNumber = req.TrackingNumber, Status = "Shipped", ShippedAt = DateTimeOffset.UtcNow };
            await repo.AddAsync(shipment);
            await _uow.SaveChangesAsync(ct);
            _logger.LogInformation("Order {OrderId} shipped with {Carrier} {Tracking}", orderId, req.Carrier, req.TrackingNumber);
        }
    }
}
