using FreshCart.Common.Orders;

namespace FreshCart.IRepository.Orders;

public interface IReturnRepository
{
    /// <summary>Returns the chronological, attributed history of one authorized return request.</summary>
    Task<IReadOnlyList<ReturnEvent>> GetHistoryAsync(Guid returnId, CancellationToken cancellationToken = default);

    /// <summary>Appends one immutable return transition in the current transaction.</summary>
    Task CreateHistoryAsync(Guid id, Guid returnId, byte status, string? note, Guid? refundId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Reads one shop return policy.</summary>
    Task<ReturnPolicyRecord?> GetPolicyAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Creates one return policy row.</summary>
    Task<int> CreatePolicyAsync(Guid id, Guid shopId, string json, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one return policy row.</summary>
    Task<int> UpdatePolicyAsync(Guid shopId, string json, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Reads historical item and delivery context for an authorized order.</summary>
    Task<IReadOnlyList<ReturnItemContext>> GetItemsAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Lists returns for an authorized order.</summary>
    Task<IReadOnlyList<ReturnRecord>> GetByOrderAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Lists returns for an authorized shop.</summary>
    Task<IReadOnlyList<ReturnRecord>> GetByShopAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Reads and locks one return request.</summary>
    Task<ReturnRecord?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Creates a pending return request.</summary>
    Task<int> CreateAsync(ReturnRecord item, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one return workflow state and its linked pending refund.</summary>
    Task<int> UpdateAsync(Guid id, byte status, string? note, Guid? refundId, Guid actorUserId, CancellationToken cancellationToken = default);
}
