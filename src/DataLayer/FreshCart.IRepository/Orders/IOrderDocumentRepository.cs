using FreshCart.Common.Orders;

namespace FreshCart.IRepository.Orders;

public interface IOrderDocumentRepository
{
    /// <summary>Reads a specific immutable invoice version; zero identifies the original.</summary>
    Task<string?> GetVersionAsync(Guid orderId, int revisionNumber, CancellationToken cancellationToken = default);
    /// <summary>Returns additional receipts actually collected for an order.</summary>
    Task<decimal> GetBalanceReceiptsAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Records one additional collection with its unique external receipt.</summary>
    Task CreateBalanceReceiptAsync(Guid id, Guid orderId, decimal amount, string receiptReference, Guid actorUserId, CancellationToken cancellationToken = default);
    /// <summary>Appends an immutable numbered invoice revision.</summary>
    Task CreateRevisionAsync(OrderDocument document, Guid revisionId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates current order totals after a customer-authorized revision.</summary>
    Task ReviseTotalsAsync(OrderSummary order, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Replaces current fulfilment details while the original document remains archived.</summary>
    Task ReviseItemAsync(OrderItemSummary item, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates an unpaid cash payment to its revised amount.</summary>
    Task RevisePendingCashAsync(Guid orderId, decimal amount, Guid actorUserId, CancellationToken cancellationToken = default);
    /// <summary>Returns the immutable document JSON for an order, or null for a legacy order.</summary>
    Task<string?> GetSnapshotAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Stores a checkout snapshot once, using the current transaction.</summary>
    Task CreateSnapshotAsync(Guid id, Guid orderId, string snapshotJson, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns the purchaser and address references for an active order.</summary>
    Task<OrderRecipient?> GetRecipientAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Returns public status changes in chronological order for an order.</summary>
    Task<IReadOnlyList<OrderTimelineEntry>> GetTimelineAsync(Guid orderId, CancellationToken cancellationToken = default);
}

