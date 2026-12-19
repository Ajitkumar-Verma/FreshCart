using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Notifications;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Notifications;
using System.Data;
using FreshCart.Common.Contracts;

namespace FreshCart.Repository.Notifications;
public sealed class NotificationRepository : INotificationRepository
{
    public async Task<IReadOnlyList<Entities.Notifications.UserNotification>> GetByUserAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Notifications.UserNotification>(
            StoredProcedures.NotificationsGetByUser,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<bool> MarkReadAsync(IUnitOfWork unitOfWork, Guid notificationId, Guid userId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.NotificationsMarkRead,
            new
            {
                NotificationId = notificationId,
                UserId = userId
            }
        );
    }

    public async Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid notificationId, Guid userId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.NotificationsSoftDelete,
            new
            {
                NotificationId = notificationId,
                UserId = userId
            }
        );
    }

    public async Task<Entities.Notifications.UserNotification?> GetByIdAsync(IUnitOfWork unitOfWork, Guid notificationId, Guid userId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Notifications.UserNotification>(
            StoredProcedures.NotificationsGetById,
            new
            {
                NotificationId = notificationId,
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public Task<PageResult<Entities.Notifications.UserNotificationPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, Guid userId, PageArguments page, bool unreadOnly, string? kind, DateTime? since)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Notifications.UserNotificationPageRecord>(unitOfWork, StoredProcedures.NotificationsGetPage, page, new { UserId = userId, UnreadOnly = unreadOnly, Kind = kind, Since = since });
    }
}
