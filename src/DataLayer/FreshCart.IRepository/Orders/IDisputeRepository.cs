using FreshCart.Common.Orders;

namespace FreshCart.IRepository.Orders;

public interface IDisputeRepository
{
    Task<bool> ExistsForOrderAsync(Guid orderId, Guid userId, CancellationToken cancellationToken = default);

    Task<OrderDispute> CreateAsync(OrderDispute dispute, Guid actorUserId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<OrderDispute>> GetPendingAsync(CancellationToken cancellationToken = default);

    Task<OrderDispute?> ResolveAsync(Guid disputeId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default);
}
