using ECommerce.Application.DTOs;

namespace ECommerce.Application.Interfaces
{
    public interface IShippingService
    {
        Task<List<ShippingMethodDto>> GetMethodsAsync(string region, CancellationToken ct = default);
        Task<ShippingCostDto> CalculateAsync(CalculateShippingRequest req, CancellationToken ct = default);
        Task ShipOrderAsync(Guid orderId, ShipOrderRequest req, CancellationToken ct = default);
    }

    public record ShippingMethodDto(string Code, string Name, decimal BasePrice);
    public record ShippingCostDto(decimal Amount, string Currency);
    public record CalculateShippingRequest(string Region, decimal Weight, decimal Amount);
    public record ShipOrderRequest(string Carrier, string TrackingNumber);
}