using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Notifications;
using FreshCart.Common.Contracts;

namespace FreshCart.IRepository.Notifications;
public interface INotificationRepository
{
    /// <summary>Returns active notifications for one user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Notifications.UserNotification>> GetByUserAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Marks an owned notification as read and returns it.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="notificationId">Notification Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> MarkReadAsync(IUnitOfWork unitOfWork, Guid notificationId, Guid userId);

    /// <summary>Soft-deletes an active notification belonging to a user.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="notificationId">Notification Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid notificationId, Guid userId);

    /// <summary>Reads UserNotification through its dedicated lookup procedure.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="notificationId">Identifier of the requested record.</param>
    /// <param name="userId">Account that must own the notification.</param>
    /// <returns>The matching visible record, or null when it is not available.</returns>
    Task<Entities.Notifications.UserNotification?> GetByIdAsync(IUnitOfWork unitOfWork, Guid notificationId, Guid userId);

    /// <summary>Returns one page of the signed-in user's active notifications and the total number of matches.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="userId">Owner of the notifications.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <param name="unreadOnly">True to return only unread notifications.</param>
    /// <param name="kind"><c>order</c> or <c>product</c>, or null for both.</param>
    /// <param name="since">Only notifications created at or after this UTC time, or null.</param>
    /// <returns>The page; <c>TotalCount</c> is 0 when the page is past the last row.</returns>
    Task<PageResult<Entities.Notifications.UserNotificationPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, Guid userId, PageArguments page, bool unreadOnly, string? kind, DateTime? since);
}
