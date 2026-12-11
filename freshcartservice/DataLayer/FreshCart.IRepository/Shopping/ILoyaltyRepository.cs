using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Shopping;
public interface ILoyaltyRepository
{
    /// <summary>Locks and sums the customer's immutable points ledger in the current transaction.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<long> GetBalanceAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns the customer's latest 200 ledger entries with saved order references.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.LoyaltyLedger>> GetLedgerAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Appends one immutable points movement with its source order.</summary>
    /// <param name="entry">Entry.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task AppendAsync(Entities.Shopping.LoyaltyLedger entry, Guid? actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Registers a newly created order for reward reconciliation.</summary>
    /// <param name="id">Id.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task TrackAsync(Guid id, Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Reads tracked order facts and existing posted reward totals.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.LoyaltyOrderState?> GetOrderStateAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Returns at most 100 due order references, optionally scoped to their owner.</summary>
    /// <param name="now">Now.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Guid>> GetDueAsync(DateTime now, Guid? userId, CancellationToken cancellationToken = default);

    /// <summary>Schedules the next reconciliation of an existing tracked order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="nextCheckOn">Next Check On.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task SetNextCheckAsync(Guid orderId, DateTime nextCheckOn, CancellationToken cancellationToken = default);

    /// <summary>Reads a shop's explicit participation or null for a shop that has never opted in.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.LoyaltyShopSettings?> GetShopAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Creates a shop's participation preference with its actor.</summary>
    /// <param name="id">Id.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="enabled">Enabled.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateShopAsync(Guid id, Guid shopId, bool enabled, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates the existing shop participation preference with its actor.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="enabled">Enabled.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateShopAsync(Guid shopId, bool enabled, Guid actorUserId, CancellationToken cancellationToken = default);
}
