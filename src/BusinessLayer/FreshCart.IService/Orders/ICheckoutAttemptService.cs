using FreshCart.Common.Orders;

namespace FreshCart.IService.Orders;

public interface ICheckoutAttemptService
{
    /// <summary>Finds an owned attempt and rejects reuse of its request identity with different purchase selections.</summary>
    Task<CheckoutAttempt?> GetAsync(Guid userId, Guid requestId, string requestHash, CancellationToken cancellationToken = default);

    /// <summary>Durably claims one owned checkout identity, preserving its original quote and provider receipt across retries.</summary>
    Task<CheckoutAttempt> ClaimAsync(Guid userId, Guid requestId, string requestHash, string snapshotHash, CheckoutQuote quote, byte method, CancellationToken cancellationToken = default);

    /// <summary>Locks and verifies lease ownership inside the caller's order transaction.</summary>
    Task EnsureLeaseAsync(CheckoutAttempt attempt, CancellationToken cancellationToken = default);

    /// <summary>Records the outcome for the matching lease in the caller's transaction or after rollback.</summary>
    Task SetStateAsync(CheckoutAttempt attempt, byte state, string? gatewayOrderId, CancellationToken cancellationToken = default);
}
