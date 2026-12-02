using FreshCart.Common.Orders;

namespace FreshCart.IRepository.Orders;

public interface IOrderDocumentRepository
{
    /// <summary>Returns the immutable document JSON for an order, or null for a legacy order.</summary>
    Task<string?> GetSnapshotAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Stores a checkout snapshot once, using the current transaction.</summary>
    Task CreateSnapshotAsync(Guid id, Guid orderId, string snapshotJson, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns the purchaser and address references for an active order.</summary>
    Task<OrderRecipient?> GetRecipientAsync(Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Returns public status changes in chronological order for an order.</summary>
    Task<IReadOnlyList<OrderTimelineEntry>> GetTimelineAsync(Guid orderId, CancellationToken cancellationToken = default);
}

