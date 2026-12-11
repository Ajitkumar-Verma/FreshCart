using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Notifications;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Notifications;
using System.Data;

namespace FreshCart.Repository.Notifications;
public sealed class NotificationRepository(IUnitOfWork unitOfWork) : INotificationRepository
{
    public async Task<IReadOnlyList<Entities.Notifications.UserNotification>> GetByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.NotificationsGetByUser,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Notifications.UserNotification>(command)).AsList();
    }

    public async Task<bool> MarkReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.NotificationsMarkRead,
            new
            {
                NotificationId = notificationId,
                UserId = userId
            },
            cancellationToken
        );
    }

    public async Task<bool> SoftDeleteAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.NotificationsSoftDelete,
            new
            {
                NotificationId = notificationId,
                UserId = userId
            },
            cancellationToken
        );
    }

    public async Task<Entities.Notifications.UserNotification?> GetByIdAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.NotificationsGetById,
            parameters: new
            {
                NotificationId = notificationId,
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Notifications.UserNotification>(command);
    }
}
