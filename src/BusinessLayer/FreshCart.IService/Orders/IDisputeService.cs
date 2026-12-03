using FreshCart.Common.Orders;

namespace FreshCart.IService.Orders;

public interface IDisputeService
{

    /// <summary>Opens an eligible customer dispute for a delivered order.</summary>
    Task<OrderDispute> CreateAsync(Guid orderId, DisputeRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists disputes awaiting platform review.</summary>
    Task<IReadOnlyList<OrderDispute>> GetPendingAsync(CancellationToken cancellationToken = default);

    /// <summary>Records the platform resolution of a pending dispute.</summary>
    Task<OrderDispute> ResolveAsync(Guid disputeId, DisputeResolutionRequest request, Guid actorUserId, CancellationToken cancellationToken = default);
}
