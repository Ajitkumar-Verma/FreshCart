using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Orders;
public interface IDisputeRepository
{
    /// <summary>Checks for a non-deleted dispute belonging to the order and customer.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> ExistsForOrderAsync(Guid orderId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one dispute in the current transaction.</summary>
    /// <param name="dispute">Dispute.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderDispute> CreateAsync(Entities.Orders.OrderDispute dispute, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Reads pending, non-deleted disputes.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderDispute>> GetPendingAsync(CancellationToken cancellationToken = default);

    /// <summary>Updates a pending dispute and returns it when the transition succeeds.</summary>
    /// <param name="disputeId">Dispute Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="resolution">Resolution.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderDispute?> ResolveAsync(Guid disputeId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default);
}
