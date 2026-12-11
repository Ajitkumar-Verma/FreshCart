using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Notifications;

namespace FreshCart.IService.Notifications;
public interface IOrderNotificationService
{
    /// <summary>Creates an inbox entry and queued customer email inside the caller's transaction.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="titleCode">Title Code.</param>
    /// <param name="messageCode">Message Code.</param>
    /// <param name="arguments">Arguments.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <param name="customerNote">Customer Note.</param>
    /// <returns>The operation result.</returns>
    Task QueueAsync(Guid orderId, string titleCode, string messageCode, object? [] arguments, Guid actorUserId, CancellationToken cancellationToken = default, string? customerNote = null);

    /// <summary>Attempts one leased email and records success or a bounded retry when SMTP is configured.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> DispatchNextAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the latest delivery attempts for administrator monitoring.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Notifications.OrderEmail>> GetRecentAsync(CancellationToken cancellationToken = default);

    /// <summary>Requeues a failed customer email without changing its order notification or inbox entry.</summary>
    /// <param name="emailId">Email Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task RetryFailedAsync(Guid emailId, Guid actorUserId, CancellationToken cancellationToken = default);
}
