using FreshCart.Common.Orders;

namespace FreshCart.IService.Orders;

public interface IReturnService
{
    /// <summary>Reads an authorized shop policy; returns are disabled until configured.</summary>
    Task<ReturnPolicy> GetPolicyAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Saves explicit product eligibility, return window and collection instructions for an authorized manager.</summary>
    Task<ReturnPolicy> SetPolicyAsync(Guid shopId, ReturnPolicy request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists an owned order's requests and currently eligible delivered item quantities.</summary>
    Task<ReturnOverview> GetMineAsync(Guid orderId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates a return only within the configured policy and remaining purchased quantity.</summary>
    Task<ReturnRecord> RequestAsync(Guid orderId, ReturnCreateRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists return requests only for a shop the actor manages.</summary>
    Task<IReadOnlyList<ReturnRecord>> GetShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Applies permitted return transitions and links received paid goods to a pending refund without executing a money transfer.</summary>
    Task<ReturnRecord> UpdateAsync(Guid shopId, Guid returnId, ReturnUpdateRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Requests the remaining eligible refund for received goods owned by the customer without duplicating an existing link.</summary>
    Task<ReturnRecord> RequestRefundAsync(Guid orderId, Guid returnId, Guid actorUserId, CancellationToken cancellationToken = default);
}
