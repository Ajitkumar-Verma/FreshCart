using FreshCart.Common.Orders;

namespace FreshCart.IService.Orders;

public interface IShipmentTrackingService
{
    /// <summary>Reads tracking metadata after checking the actor can manage this shipment's shop.</summary>
    Task<ShipmentTracking> GetAsync(Guid shopId, Guid shopOrderId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Saves manual tracking or delivery exceptions for an authorized active shipment and queues an update; delivery confirmation requires Delivered status.</summary>
    Task<ShipmentTracking> SetAsync(Guid shopId, Guid shopOrderId, ShipmentTrackingRequest request, Guid actorUserId, CancellationToken cancellationToken = default);
}
