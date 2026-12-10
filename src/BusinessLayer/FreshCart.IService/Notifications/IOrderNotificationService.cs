using FreshCart.Common.Notifications;

namespace FreshCart.IService.Notifications;

public interface IOrderNotificationService
{
    /// <summary>Creates an inbox entry and queued customer email inside the caller's transaction.</summary>
    Task QueueAsync(Guid orderId, string titleCode, string messageCode, object?[] arguments, Guid actorUserId, CancellationToken cancellationToken = default, string? customerNote = null);

    /// <summary>Attempts one leased email and records success or a bounded retry when SMTP is configured.</summary>
    Task<bool> DispatchNextAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the latest delivery attempts for administrator monitoring.</summary>
    Task<IReadOnlyList<OrderEmail>> GetRecentAsync(CancellationToken cancellationToken = default);

    /// <summary>Requeues a failed customer email without changing its order notification or inbox entry.</summary>
    Task RetryFailedAsync(Guid emailId, Guid actorUserId, CancellationToken cancellationToken = default);
}

