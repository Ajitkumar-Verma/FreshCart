using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Persistence;
using FreshCart.Common.Contracts;
namespace FreshCart.IService.Shopping;
/// <summary>Maintains the append-only reward points ledger and shop participation.</summary>
public interface ILoyaltyService
{
    /// <summary>Reconciles due owned orders and returns the customer's balance and recent immutable ledger.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.LoyaltyWallet> GetWalletAsync(Guid userId);

    /// <summary>Reads currently spendable points, preserving the caller's transaction locks.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<int> GetAvailableAsync(Guid userId);

    /// <summary>Reads currently spendable points inside the caller's open unit of work, preserving its transaction locks.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<int> GetAvailableAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Reads whether a shop has explicitly opted into the reward-discount program.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsShopEnabledAsync(Guid shopId);

    /// <summary>Reads whether a shop has opted into the reward-discount program inside the caller's open unit of work.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsShopEnabledAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Reads participation settings after checking shop access.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.LoyaltyShopSettings> GetShopAsync(Guid shopId, Guid actorUserId);

    /// <summary>Saves owner/manager-authorized shop participation with an audit entry.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task SetShopAsync(Guid shopId, DTOs.Shopping.LoyaltyParticipationInput request, Guid actorUserId);

    /// <summary>Records eligible new-order tracking and a checked debit inside the checkout transaction.</summary>
    /// <param name="unitOfWork">The checkout transaction; the caller commits it.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="orderNumber">Order Number.</param>
    /// <param name="points">Points.</param>
    /// <param name="eligible">Eligible.</param>
    /// <returns>The operation result.</returns>
    Task RegisterOrderAsync(IUnitOfWork unitOfWork, Guid userId, Guid orderId, string orderNumber, int points, bool eligible);

    /// <summary>Reconciles earned and returned points atomically, participating in an existing transaction when present.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task ReconcileAsync(Guid orderId);

    /// <summary>Reconciles earned and returned points inside the caller's open unit of work; the caller commits it.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task ReconcileAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Reconciles a bounded batch of due reward orders.</summary>
    /// <returns>The operation result.</returns>
    Task ProcessDueAsync();

    /// <summary>Pages the signed-in customer's reward points history with server-side search, an earned or used filter, and sorting.</summary>
    /// <param name="userId">Owner of the ledger.</param>
    /// <param name="request">Page, page size, query, sort, direction and filters.</param>
    /// <returns>One page of ledger entries with the total number of matches.</returns>
    /// <exception cref="FreshCart.Common.Exceptions.ValidationAppException">The paging values, the sort key, the direction or a filter are not allowed.</exception>
    Task<PageResult<DTOs.Shopping.LoyaltyEntry>> GetLedgerPageAsync(Guid userId, DTOs.Shopping.LoyaltyLedgerPageInput request);
}
