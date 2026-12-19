using DTOs = FreshCart.Common.Dto;

namespace FreshCart.IService.Orders;
/// <summary>Maintains manual shipment tracking for shop orders.</summary>
public interface IShipmentTrackingService
{
    /// <summary>Reads tracking metadata after checking the actor can manage this shipment's shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.ShipmentTracking> GetAsync(Guid shopId, Guid shopOrderId, Guid actorUserId);

    /// <summary>Saves manual tracking or delivery exceptions for an authorized active shipment and queues an update; delivery confirmation requires Delivered status.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.ShipmentTracking> SetAsync(Guid shopId, Guid shopOrderId, DTOs.Orders.ShipmentTrackingInput request, Guid actorUserId);
}
