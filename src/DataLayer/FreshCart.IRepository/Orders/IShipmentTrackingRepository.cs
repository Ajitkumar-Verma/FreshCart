using FreshCart.Common.Orders;

namespace FreshCart.IRepository.Orders;

public interface IShipmentTrackingRepository
{
    /// <summary>Reads tracking metadata for a shipment already authorized by a service.</summary>
    Task<ShipmentTracking?> GetAsync(Guid shopOrderId, CancellationToken cancellationToken = default);

    /// <summary>Creates one manual tracking metadata row.</summary>
    Task<ShipmentTracking> CreateAsync(Guid id, Guid shopOrderId, ShipmentTrackingRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one manual tracking metadata row.</summary>
    Task<ShipmentTracking> UpdateAsync(Guid shopOrderId, ShipmentTrackingRequest request, Guid actorUserId, CancellationToken cancellationToken = default);
}
