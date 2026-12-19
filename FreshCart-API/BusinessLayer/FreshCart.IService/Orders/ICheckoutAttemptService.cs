using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Persistence;

namespace FreshCart.IService.Orders;
/// <summary>Persists the idempotent identity and lease of a checkout so a request can be claimed, retried and replayed.</summary>
public interface ICheckoutAttemptService
{
    /// <summary>Finds an owned attempt and rejects reuse of its request identity with different purchase selections.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="requestId">Request Id.</param>
    /// <param name="requestHash">Request Hash.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.CheckoutAttempt?> GetAsync(Guid userId, Guid requestId, string requestHash);

    /// <summary>Finds an owned attempt through the caller's open unit of work.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="requestId">Request Id.</param>
    /// <param name="requestHash">Request Hash.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.CheckoutAttempt?> GetAsync(IUnitOfWork unitOfWork, Guid userId, Guid requestId, string requestHash);

    /// <summary>Durably claims one owned checkout identity in its own committed transaction, preserving its original quote and provider receipt across retries.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="requestId">Request Id.</param>
    /// <param name="requestHash">Request Hash.</param>
    /// <param name="snapshotHash">Snapshot Hash.</param>
    /// <param name="quote">Quote.</param>
    /// <param name="method">Method.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.CheckoutAttempt> ClaimAsync(Guid userId, Guid requestId, string requestHash, string snapshotHash, DTOs.Orders.CheckoutQuote quote, byte method);

    /// <summary>Locks and verifies lease ownership inside the caller's order transaction.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="attempt">Attempt.</param>
    /// <returns>The operation result.</returns>
    Task EnsureLeaseAsync(IUnitOfWork unitOfWork, DTOs.Orders.CheckoutAttempt attempt);

    /// <summary>Records the outcome for the matching lease in the caller's transaction.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="attempt">Attempt.</param>
    /// <param name="state">State.</param>
    /// <param name="gatewayOrderId">Gateway Order Id.</param>
    /// <returns>The operation result.</returns>
    Task SetStateAsync(IUnitOfWork unitOfWork, DTOs.Orders.CheckoutAttempt attempt, byte state, string? gatewayOrderId);

    /// <summary>Records the outcome for the matching lease in its own committed transaction, for use after the order transaction has rolled back.</summary>
    /// <param name="attempt">Attempt.</param>
    /// <param name="state">State.</param>
    /// <param name="gatewayOrderId">Gateway Order Id.</param>
    /// <returns>The operation result.</returns>
    Task SetStateAsync(DTOs.Orders.CheckoutAttempt attempt, byte state, string? gatewayOrderId);
}
