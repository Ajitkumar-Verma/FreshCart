using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IService.Shopping;
public interface ILoyaltyService
{
    /// <summary>Reconciles due owned orders and returns the customer's balance and recent immutable ledger.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.LoyaltyWallet> GetWalletAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Reads currently spendable points, preserving the caller's transaction locks.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<int> GetAvailableAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Reads whether a shop has explicitly opted into the reward-discount program.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsShopEnabledAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Reads participation settings after checking shop access.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.LoyaltyShopSettings> GetShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Saves owner/manager-authorized shop participation with an audit entry.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task SetShopAsync(Guid shopId, DTOs.Shopping.LoyaltyParticipationInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Records eligible new-order tracking and a checked debit inside the checkout transaction.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="orderNumber">Order Number.</param>
    /// <param name="points">Points.</param>
    /// <param name="eligible">Eligible.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task RegisterOrderAsync(Guid userId, Guid orderId, string orderNumber, int points, bool eligible, CancellationToken cancellationToken = default);

    /// <summary>Reconciles earned and returned points atomically, participating in an existing transaction when present.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ReconcileAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Reconciles a bounded batch of due reward orders.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ProcessDueAsync(CancellationToken cancellationToken = default);
}
