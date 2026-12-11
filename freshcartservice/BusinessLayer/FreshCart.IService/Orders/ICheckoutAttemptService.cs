using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Orders;
public interface ICheckoutAttemptService
{
    /// <summary>Finds an owned attempt and rejects reuse of its request identity with different purchase selections.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="requestId">Request Id.</param>
    /// <param name="requestHash">Request Hash.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.CheckoutAttempt?> GetAsync(Guid userId, Guid requestId, string requestHash, CancellationToken cancellationToken = default);

    /// <summary>Durably claims one owned checkout identity, preserving its original quote and provider receipt across retries.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="requestId">Request Id.</param>
    /// <param name="requestHash">Request Hash.</param>
    /// <param name="snapshotHash">Snapshot Hash.</param>
    /// <param name="quote">Quote.</param>
    /// <param name="method">Method.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.CheckoutAttempt> ClaimAsync(Guid userId, Guid requestId, string requestHash, string snapshotHash, Entities.Orders.CheckoutQuote quote, byte method, CancellationToken cancellationToken = default);

    /// <summary>Locks and verifies lease ownership inside the caller's order transaction.</summary>
    /// <param name="attempt">Attempt.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task EnsureLeaseAsync(Entities.Orders.CheckoutAttempt attempt, CancellationToken cancellationToken = default);

    /// <summary>Records the outcome for the matching lease in the caller's transaction or after rollback.</summary>
    /// <param name="attempt">Attempt.</param>
    /// <param name="state">State.</param>
    /// <param name="gatewayOrderId">Gateway Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task SetStateAsync(Entities.Orders.CheckoutAttempt attempt, byte state, string? gatewayOrderId, CancellationToken cancellationToken = default);
}
