using FreshCart.Common.Shopping;

namespace FreshCart.IRepository.Shopping;

public interface ILoyaltyRepository
{
    /// <summary>Locks and sums the customer's immutable points ledger in the current transaction.</summary>
    Task<long> GetBalanceAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns the customer's latest 200 ledger entries with saved order references.</summary>
    Task<IReadOnlyList<LoyaltyEntry>> GetLedgerAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Appends one immutable points movement with its source order.</summary>
    Task AppendAsync(LoyaltyEntry entry, Guid? actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Registers a newly created order for reward reconciliation.</summary>
    Task TrackAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Reads tracked order facts and existing posted reward totals.</summary>
    Task<LoyaltyOrderState?> GetOrderStateAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Returns at most 100 due order references, optionally scoped to their owner.</summary>
    Task<IReadOnlyList<Guid>> GetDueAsync(DateTime now, Guid? userId, CancellationToken cancellationToken = default);

    /// <summary>Schedules the next reconciliation of an existing tracked order.</summary>
    Task SetNextCheckAsync(Guid orderId, DateTime nextCheckOn, CancellationToken cancellationToken = default);

    /// <summary>Reads a shop's explicit participation or null for a shop that has never opted in.</summary>
    Task<LoyaltyShopSettings?> GetShopAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Creates a shop's participation preference with its actor.</summary>
    Task CreateShopAsync(Guid shopId, bool enabled, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates the existing shop participation preference with its actor.</summary>
    Task UpdateShopAsync(Guid shopId, bool enabled, Guid actorUserId, CancellationToken cancellationToken = default);
}
