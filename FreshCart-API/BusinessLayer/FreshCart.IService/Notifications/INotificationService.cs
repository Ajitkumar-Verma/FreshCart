using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Notifications;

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
}
