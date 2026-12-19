using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;

namespace FreshCart.IRepository.Orders;
public interface IPurchaseReliabilityRepository
{
    /// <summary>Reads the customer owning an order after its transaction lock is acquired.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<Guid> GetOrderOwnerAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Reads and locks a checkout request inside the current transaction when one exists.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="requestId">Request Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.CheckoutAttempt?> GetAttemptAsync(IUnitOfWork unitOfWork, Guid userId, Guid requestId);

    /// <summary>Inserts one durable checkout attempt.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="attempt">Attempt.</param>
    /// <returns>The operation result.</returns>
    Task<int> CreateAttemptAsync(IUnitOfWork unitOfWork, Entities.Orders.CheckoutAttempt attempt);

    /// <summary>Updates a locked checkout attempt lease.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="attempt">Attempt.</param>
    /// <returns>The operation result.</returns>
    Task<int> AcquireAttemptAsync(IUnitOfWork unitOfWork, Entities.Orders.CheckoutAttempt attempt);

    /// <summary>Updates a checkout attempt only while its lease identity still matches.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="id">Id.</param>
    /// <param name="leaseId">Lease Id.</param>
    /// <param name="state">State.</param>
    /// <param name="gatewayOrderId">Gateway Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<int> SetAttemptStateAsync(IUnitOfWork unitOfWork, Guid id, Guid leaseId, byte state, string? gatewayOrderId);

    /// <summary>Reads and locks one provider event identity for duplicate processing protection.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="eventId">Event Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.PaymentWebhookReceipt?> GetWebhookAsync(IUnitOfWork unitOfWork, string eventId);

    /// <summary>Records one successfully processed signed provider event.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="id">Id.</param>
    /// <param name="eventId">Event Id.</param>
    /// <param name="bodyHash">Body Hash.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<int> CreateWebhookAsync(IUnitOfWork unitOfWork, Guid id, string eventId, string bodyHash, Guid orderId);

    /// <summary>Finds and locks a local payment by its immutable provider order identifier.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="gatewayOrderId">Gateway Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.PaymentRecord?> GetPaymentByGatewayAsync(IUnitOfWork unitOfWork, string gatewayOrderId);

    /// <summary>Lists pending online payments whose last reconciliation is due.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="take">Take.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.PaymentRecord>> GetReconciliationCandidatesAsync(IUnitOfWork unitOfWork, int take);

    /// <summary>Updates the last server reconciliation time of one payment.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="paymentId">Payment Id.</param>
    /// <returns>The operation result.</returns>
    Task<int> MarkReconciledAsync(IUnitOfWork unitOfWork, Guid paymentId);
}
