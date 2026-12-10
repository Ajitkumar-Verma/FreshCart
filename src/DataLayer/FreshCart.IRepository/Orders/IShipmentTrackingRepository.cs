using FreshCart.Common.Orders;

namespace FreshCart.IRepository.Orders;
public interface IShipmentTrackingRepository
{
    /// <summary>Reads tracking metadata for a shipment already authorized by a service.</summary>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<ShipmentTracking?> GetAsync(Guid shopOrderId, CancellationToken cancellationToken = default);

    /// <summary>Creates one manual tracking metadata row.</summary>
    /// <param name="id">Id.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<ShipmentTracking> CreateAsync(Guid id, Guid shopOrderId, ShipmentTrackingRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one manual tracking metadata row.</summary>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<ShipmentTracking> UpdateAsync(Guid shopOrderId, ShipmentTrackingRequest request, Guid actorUserId, CancellationToken cancellationToken = default);
}
