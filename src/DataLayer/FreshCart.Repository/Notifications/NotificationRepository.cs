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
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.NotificationsGetByUser, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Notifications.UserNotification>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Notifications.UserNotification?> MarkReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.NotificationsMarkRead, parameters: new { NotificationId = notificationId, UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Notifications.UserNotification>(command);
        }, cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.NotificationsSoftDelete, parameters: new { NotificationId = notificationId, UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }
}
