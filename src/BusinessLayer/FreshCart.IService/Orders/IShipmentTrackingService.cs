using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Orders;
public interface IShipmentTrackingService
{
    /// <summary>Reads tracking metadata after checking the actor can manage this shipment's shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.ShipmentTracking> GetAsync(Guid shopId, Guid shopOrderId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Saves manual tracking or delivery exceptions for an authorized active shipment and queues an update; delivery confirmation requires Delivered status.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.ShipmentTracking> SetAsync(Guid shopId, Guid shopOrderId, Entities.Orders.ShipmentTrackingRequest request, Guid actorUserId, CancellationToken cancellationToken = default);
}
