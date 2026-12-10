using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Orders;
public interface IPurchaseReliabilityRepository
{
    /// <summary>Reads the customer owning an order after its transaction lock is acquired.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Guid> GetOrderOwnerAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Reads and locks a checkout request inside the current transaction when one exists.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="requestId">Request Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.CheckoutAttempt?> GetAttemptAsync(Guid userId, Guid requestId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one durable checkout attempt.</summary>
    /// <param name="attempt">Attempt.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<int> CreateAttemptAsync(Entities.Orders.CheckoutAttempt attempt, CancellationToken cancellationToken = default);

    /// <summary>Updates a locked checkout attempt lease.</summary>
    /// <param name="attempt">Attempt.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<int> AcquireAttemptAsync(Entities.Orders.CheckoutAttempt attempt, CancellationToken cancellationToken = default);

    /// <summary>Updates a checkout attempt only while its lease identity still matches.</summary>
    /// <param name="id">Id.</param>
    /// <param name="leaseId">Lease Id.</param>
    /// <param name="state">State.</param>
    /// <param name="gatewayOrderId">Gateway Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<int> SetAttemptStateAsync(Guid id, Guid leaseId, byte state, string? gatewayOrderId, CancellationToken cancellationToken = default);

    /// <summary>Reads and locks one provider event identity for duplicate processing protection.</summary>
    /// <param name="eventId">Event Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.PaymentWebhookReceipt?> GetWebhookAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Records one successfully processed signed provider event.</summary>
    /// <param name="id">Id.</param>
    /// <param name="eventId">Event Id.</param>
    /// <param name="bodyHash">Body Hash.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<int> CreateWebhookAsync(Guid id, string eventId, string bodyHash, Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Finds and locks a local payment by its immutable provider order identifier.</summary>
    /// <param name="gatewayOrderId">Gateway Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.PaymentRecord?> GetPaymentByGatewayAsync(string gatewayOrderId, CancellationToken cancellationToken = default);

    /// <summary>Lists pending online payments whose last reconciliation is due.</summary>
    /// <param name="take">Take.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.PaymentRecord>> GetReconciliationCandidatesAsync(int take, CancellationToken cancellationToken = default);

    /// <summary>Updates the last server reconciliation time of one payment.</summary>
    /// <param name="paymentId">Payment Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<int> MarkReconciledAsync(Guid paymentId, CancellationToken cancellationToken = default);
}
