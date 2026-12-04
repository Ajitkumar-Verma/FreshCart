using FreshCart.Common.Orders;

namespace FreshCart.IRepository.Orders;

public interface IPurchaseReliabilityRepository
{
    /// <summary>Reads the customer owning an order after its transaction lock is acquired.</summary>
    Task<Guid> GetOrderOwnerAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Reads and locks a checkout request inside the current transaction when one exists.</summary>
    Task<CheckoutAttempt?> GetAttemptAsync(Guid userId, Guid requestId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one durable checkout attempt.</summary>
    Task<int> CreateAttemptAsync(CheckoutAttempt attempt, CancellationToken cancellationToken = default);

    /// <summary>Updates a locked checkout attempt lease.</summary>
    Task<int> AcquireAttemptAsync(CheckoutAttempt attempt, CancellationToken cancellationToken = default);

    /// <summary>Updates a checkout attempt only while its lease identity still matches.</summary>
    Task<int> SetAttemptStateAsync(Guid id, Guid leaseId, byte state, string? gatewayOrderId, CancellationToken cancellationToken = default);

    /// <summary>Reads and locks one provider event identity for duplicate processing protection.</summary>
    Task<PaymentWebhookReceipt?> GetWebhookAsync(string eventId, CancellationToken cancellationToken = default);

    /// <summary>Records one successfully processed signed provider event.</summary>
    Task<int> CreateWebhookAsync(Guid id, string eventId, string bodyHash, Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Finds and locks a local payment by its immutable provider order identifier.</summary>
    Task<PaymentRecord?> GetPaymentByGatewayAsync(string gatewayOrderId, CancellationToken cancellationToken = default);

    /// <summary>Lists pending online payments whose last reconciliation is due.</summary>
    Task<IReadOnlyList<PaymentRecord>> GetReconciliationCandidatesAsync(int take, CancellationToken cancellationToken = default);

    /// <summary>Updates the last server reconciliation time of one payment.</summary>
    Task<int> MarkReconciledAsync(Guid paymentId, CancellationToken cancellationToken = default);
}
