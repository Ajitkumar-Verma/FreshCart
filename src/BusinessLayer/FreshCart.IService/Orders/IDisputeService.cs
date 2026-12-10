using FreshCart.Common.Orders;

namespace FreshCart.IService.Orders;
public interface IDisputeService
{
    /// <summary>Opens an eligible customer dispute for a delivered order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<OrderDispute> CreateAsync(Guid orderId, DisputeRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists disputes awaiting platform review.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<OrderDispute>> GetPendingAsync(CancellationToken cancellationToken = default);

    /// <summary>Records the platform resolution of a pending dispute.</summary>
    /// <param name="disputeId">Dispute Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<OrderDispute> ResolveAsync(Guid disputeId, DisputeResolutionRequest request, Guid actorUserId, CancellationToken cancellationToken = default);
}
