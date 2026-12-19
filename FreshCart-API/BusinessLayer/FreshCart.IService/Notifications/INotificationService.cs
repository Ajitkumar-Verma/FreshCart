using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Notifications;
using FreshCart.Common.Contracts;

namespace FreshCart.IService.Notifications;
/// <summary>Manages a user's in-app notifications.</summary>
public interface INotificationService
{
    /// <summary>Lists notifications for the authenticated user.</summary>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Notifications.UserNotification>> GetMineAsync(Guid userId);

    /// <summary>Marks one owned notification as read.</summary>
    /// <param name="notificationId">Notification Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Notifications.UserNotification> MarkReadAsync(Guid notificationId, Guid userId);

    /// <summary>Soft-deletes one owned notification.</summary>
    /// <param name="notificationId">Notification Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid notificationId, Guid userId);

    /// <summary>Pages the signed-in user's active notifications with server-side search, read and type filters, and sorting.</summary>
    /// <param name="userId">Owner of the notifications.</param>
    /// <param name="request">Page, page size, query, sort, direction and filters.</param>
    /// <returns>One page of notifications with the total number of matches.</returns>
    /// <exception cref="FreshCart.Common.Exceptions.ValidationAppException">The paging values, the sort key, the direction or a filter are not allowed.</exception>
    Task<PageResult<DTOs.Notifications.UserNotification>> GetPageAsync(Guid userId, DTOs.Notifications.NotificationPageInput request);
}
