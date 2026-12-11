using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Notifications;

namespace FreshCart.IService.Notifications;
public interface INotificationService
{
    /// <summary>Lists notifications for the authenticated user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Notifications.UserNotification>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Marks one owned notification as read.</summary>
    /// <param name="notificationId">Notification Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Notifications.UserNotification> MarkReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one owned notification.</summary>
    /// <param name="notificationId">Notification Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default);
}
