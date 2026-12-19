using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Notifications;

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
}
