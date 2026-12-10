using FreshCart.Common.Shopping;

namespace FreshCart.IService.Shopping;

public interface ILoyaltyService
{
    /// <summary>Reconciles due owned orders and returns the customer's balance and recent immutable ledger.</summary>
    Task<LoyaltyWallet> GetWalletAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Reads currently spendable points, preserving the caller's transaction locks.</summary>
    Task<int> GetAvailableAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Reads whether a shop has explicitly opted into the reward-discount program.</summary>
    Task<bool> IsShopEnabledAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Reads participation settings after checking shop access.</summary>
    Task<LoyaltyShopSettings> GetShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Saves owner/manager-authorized shop participation with an audit entry.</summary>
    Task SetShopAsync(Guid shopId, LoyaltyParticipationRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Records eligible new-order tracking and a checked debit inside the checkout transaction.</summary>
    Task RegisterOrderAsync(Guid userId, Guid orderId, string orderNumber, int points, bool eligible, CancellationToken cancellationToken = default);

    /// <summary>Reconciles earned and returned points atomically, participating in an existing transaction when present.</summary>
    Task ReconcileAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Reconciles a bounded batch of due reward orders.</summary>
    Task ProcessDueAsync(CancellationToken cancellationToken = default);
}
