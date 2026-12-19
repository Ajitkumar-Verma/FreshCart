using FreshCart.Common.Contracts;
using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Notifications;
using FreshCart.Common.Persistence;

namespace FreshCart.IService.Notifications;
/// <summary>Queues order notifications and delivers queued order emails.</summary>
public interface IOrderNotificationService
{
    /// <summary>Creates an inbox entry and queued customer email in its own unit of work.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="titleCode">Title Code.</param>
    /// <param name="messageCode">Message Code.</param>
    /// <param name="arguments">Arguments.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="customerNote">Customer Note.</param>
    /// <returns>The operation result.</returns>
    Task QueueAsync(Guid orderId, string titleCode, string messageCode, object? [] arguments, Guid actorUserId, string? customerNote = null);

    /// <summary>Creates an inbox entry and queued customer email inside the caller's transaction; the caller commits.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="titleCode">Title Code.</param>
    /// <param name="messageCode">Message Code.</param>
    /// <param name="arguments">Arguments.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="customerNote">Customer Note.</param>
    /// <returns>The operation result.</returns>
    Task QueueAsync(IUnitOfWork unitOfWork, Guid orderId, string titleCode, string messageCode, object? [] arguments, Guid actorUserId, string? customerNote = null);

    /// <summary>Attempts one leased email and records success or a bounded retry when SMTP is configured.</summary>
    /// <returns>The operation result.</returns>
    Task<bool> DispatchNextAsync();

    /// <summary>Returns the latest delivery attempts for administrator monitoring.</summary>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Notifications.OrderEmail>> GetRecentAsync();

    /// <summary>Pages the order emails with server-side search, status filter and sorting.</summary>
    /// <param name="request">Page, page size, search text, sort key, direction and filters.</param>
    /// <returns>One page of records with the total number of matches.</returns>
    Task<PageResult<DTOs.Notifications.OrderEmail>> GetPageAsync(DTOs.Notifications.OrderEmailPageInput request);

    /// <summary>Requeues a failed customer email without changing its order notification or inbox entry.</summary>
    /// <param name="emailId">Email Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task RetryFailedAsync(Guid emailId, Guid actorUserId);
}
