using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Orders;
public interface IShipmentTrackingRepository
{
    /// <summary>Reads tracking metadata for a shipment already authorized by a service.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.ShipmentTracking?> GetAsync(IUnitOfWork unitOfWork, Guid shopOrderId);

    /// <summary>Creates one manual tracking metadata row.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="id">Id.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Guid id, Guid shopOrderId, Entities.Orders.ShipmentTrackingDetails request, Guid actorUserId);

    /// <summary>Updates one manual tracking metadata row.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="shopOrderId">Shop Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Guid shopOrderId, Entities.Orders.ShipmentTrackingDetails request, Guid actorUserId);
}
