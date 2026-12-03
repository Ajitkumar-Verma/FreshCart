using FreshCart.Common.Orders;

namespace FreshCart.IRepository.Orders;

public interface IDisputeRepository
{

    /// <summary>Checks for a non-deleted dispute belonging to the order and customer.</summary>
    Task<bool> ExistsForOrderAsync(Guid orderId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one dispute in the current transaction.</summary>
    Task<OrderDispute> CreateAsync(OrderDispute dispute, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Reads pending, non-deleted disputes.</summary>
    Task<IReadOnlyList<OrderDispute>> GetPendingAsync(CancellationToken cancellationToken = default);

    /// <summary>Updates a pending dispute and returns it when the transition succeeds.</summary>
    Task<OrderDispute?> ResolveAsync(Guid disputeId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default);
}
