using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;
using FreshCart.Common.Contracts;

namespace FreshCart.IRepository.Shopping;
public interface ILoyaltyRepository
{
    /// <summary>Locks and sums the customer's immutable points ledger in the current transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<long> GetBalanceAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Returns the customer's latest 200 ledger entries with saved order references.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.LoyaltyLedger>> GetLedgerAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Appends one immutable points movement with its source order.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="entry">Entry.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task AppendAsync(IUnitOfWork unitOfWork, Entities.Shopping.LoyaltyLedger entry, Guid? actorUserId);

    /// <summary>Registers a newly created order for reward reconciliation.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="id">Id.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task TrackAsync(IUnitOfWork unitOfWork, Guid id, Guid orderId);

    /// <summary>Reads tracked order facts and existing posted reward totals.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.LoyaltyOrderState?> GetOrderStateAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Returns at most 100 due order references, optionally scoped to their owner.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="now">Now.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Guid>> GetDueAsync(IUnitOfWork unitOfWork, DateTime now, Guid? userId);

    /// <summary>Schedules the next reconciliation of an existing tracked order.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="nextCheckOn">Next Check On.</param>
    /// <returns>The operation result.</returns>
    Task SetNextCheckAsync(IUnitOfWork unitOfWork, Guid orderId, DateTime nextCheckOn);

    /// <summary>Reads a shop's explicit participation or null for a shop that has never opted in.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.LoyaltyShopSettings?> GetShopAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Creates a shop's participation preference with its actor.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="id">Id.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="enabled">Enabled.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateShopAsync(IUnitOfWork unitOfWork, Guid id, Guid shopId, bool enabled, Guid actorUserId);

    /// <summary>Updates the existing shop participation preference with its actor.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="enabled">Enabled.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task UpdateShopAsync(IUnitOfWork unitOfWork, Guid shopId, bool enabled, Guid actorUserId);

    /// <summary>Returns one page of the signed-in customer's reward points history and the total number of matches.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="userId">Owner of the ledger.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <param name="entryType"><c>earned</c> (points above 0), <c>used</c> (points below 0) or null for both.</param>
    /// <returns>The page; <c>TotalCount</c> is 0 when the page is past the last row.</returns>
    Task<PageResult<Entities.Shopping.LoyaltyLedgerPageRecord>> GetLedgerPageAsync(IUnitOfWork unitOfWork, Guid userId, PageArguments page, string? entryType);
}
