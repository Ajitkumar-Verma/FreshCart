using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Orders;
public interface IOrderDocumentRepository
{
    /// <summary>Reads a specific immutable invoice version; zero identifies the original.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="revisionNumber">Revision Number.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<string?> GetVersionAsync(Guid orderId, int revisionNumber, CancellationToken cancellationToken = default);

    /// <summary>Returns additional receipts actually collected for an order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<decimal> GetBalanceReceiptsAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Records one additional collection with its unique external receipt.</summary>
    /// <param name="id">Id.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="amount">Amount.</param>
    /// <param name="receiptReference">Receipt Reference.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateBalanceReceiptAsync(Guid id, Guid orderId, decimal amount, string receiptReference, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Appends an immutable numbered invoice revision.</summary>
    /// <param name="document">Document.</param>
    /// <param name="revisionId">Revision Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateRevisionAsync(Entities.Orders.OrderDocument document, Guid revisionId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates current order totals after a customer-authorized revision.</summary>
    /// <param name="order">Order.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ReviseTotalsAsync(Entities.Orders.OrderSummary order, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Replaces current fulfilment details while the original document remains archived.</summary>
    /// <param name="item">Item.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ReviseItemAsync(Entities.Orders.OrderItemSummary item, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates an unpaid cash payment to its revised amount.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="amount">Amount.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task RevisePendingCashAsync(Guid orderId, decimal amount, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns the immutable document JSON for an order, or null for a legacy order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<string?> GetSnapshotAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Stores a checkout snapshot once, using the current transaction.</summary>
    /// <param name="id">Id.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="snapshotJson">Snapshot Json.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateSnapshotAsync(Guid id, Guid orderId, string snapshotJson, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns the purchaser and address references for an active order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderRecipient?> GetRecipientAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Returns public status changes in chronological order for an order.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Orders.OrderTimelineEntry>> GetTimelineAsync(Guid orderId, CancellationToken cancellationToken = default);
}
