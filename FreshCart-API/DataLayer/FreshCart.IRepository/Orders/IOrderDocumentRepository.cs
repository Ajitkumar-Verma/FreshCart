using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;

namespace FreshCart.IRepository.Orders;
public interface IOrderDocumentRepository
{
    /// <summary>Reads a specific immutable invoice version; zero identifies the original.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="revisionNumber">Revision Number.</param>
    /// <returns>The operation result.</returns>
    Task<string?> GetVersionAsync(IUnitOfWork unitOfWork, Guid orderId, int revisionNumber);

    /// <summary>Returns additional receipts actually collected for an order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<decimal> GetBalanceReceiptsAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Records one additional collection with its unique external receipt.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="id">Id.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="amount">Amount.</param>
    /// <param name="receiptReference">Receipt Reference.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateBalanceReceiptAsync(IUnitOfWork unitOfWork, Guid id, Guid orderId, decimal amount, string receiptReference, Guid actorUserId);

    /// <summary>Appends an immutable numbered invoice revision.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="document">Document.</param>
    /// <param name="revisionId">Revision Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateRevisionAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderDocument document, Guid revisionId, Guid actorUserId);

    /// <summary>Updates current order totals after a customer-authorized revision.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="order">Order.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task ReviseTotalsAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderSummary order, Guid actorUserId);

    /// <summary>Replaces current fulfilment details while the original document remains archived.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="item">Item.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task ReviseItemAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderItemSummary item, Guid actorUserId);

    /// <summary>Updates an unpaid cash payment to its revised amount.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="amount">Amount.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task RevisePendingCashAsync(IUnitOfWork unitOfWork, Guid orderId, decimal amount, Guid actorUserId);

    /// <summary>Returns the immutable document JSON for an order, or null for a legacy order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<string?> GetSnapshotAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Stores a checkout snapshot once, using the current transaction.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="id">Id.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="snapshotJson">Snapshot Json.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateSnapshotAsync(IUnitOfWork unitOfWork, Guid id, Guid orderId, string snapshotJson, Guid actorUserId);

    /// <summary>Returns the purchaser and address references for an active order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderRecipient?> GetRecipientAsync(IUnitOfWork unitOfWork, Guid orderId);

    /// <summary>Returns public status changes in chronological order for an order.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderTimelineEntry>> GetTimelineAsync(IUnitOfWork unitOfWork, Guid orderId);
}
