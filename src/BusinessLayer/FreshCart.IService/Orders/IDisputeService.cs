using FreshCart.Common.Orders;

namespace FreshCart.IService.Orders;

public interface IDisputeService
{
    Task<OrderDispute> CreateAsync(Guid orderId, DisputeRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderDispute>> GetPendingAsync(CancellationToken cancellationToken = default);

    Task<OrderDispute> ResolveAsync(Guid disputeId, DisputeResolutionRequest request, Guid actorUserId, CancellationToken cancellationToken = default);
}
