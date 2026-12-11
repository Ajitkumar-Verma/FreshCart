using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Notifications;

namespace FreshCart.IRepository.Notifications;
public interface INotificationRepository
{
    /// <summary>Returns active notifications for one user.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Notifications.UserNotification>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Marks an owned notification as read and returns it.</summary>
    /// <param name="notificationId">Notification Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> MarkReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes an active notification belonging to a user.</summary>
    /// <param name="notificationId">Notification Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Reads UserNotification through its dedicated lookup procedure.</summary>
    /// <param name="notificationId">Identifier of the requested record.</param>
    /// <param name="userId">Account that must own the notification.</param>
    /// <param name="cancellationToken">Cancels the database read.</param>
    /// <returns>The matching visible record, or null when it is not available.</returns>
    Task<Entities.Notifications.UserNotification?> GetByIdAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default);
}
