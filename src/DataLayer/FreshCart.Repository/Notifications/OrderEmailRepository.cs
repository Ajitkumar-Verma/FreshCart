using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Notifications;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Notifications;
using System.Data;

namespace FreshCart.Repository.Notifications;
public sealed class OrderEmailRepository(IUnitOfWork unitOfWork) : IOrderEmailRepository
{
    public async Task CreateAsync(Entities.Notifications.OrderEmail email, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.OrderEmailsCreate, parameters: new { email.Id, email.OrderId, email.UserId, email.Recipient, email.Title, email.Message, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task CreateInboxAsync(Entities.Notifications.OrderEmail email, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.OrderEmailsCreateInbox, parameters: new { email.Id, email.UserId, email.Title, email.Message, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<Entities.Notifications.OrderEmail?> ClaimAsync(Guid leaseToken, int leaseSeconds, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.OrderEmailsClaim, parameters: new { LeaseToken = leaseToken, LeaseSeconds = leaseSeconds }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<Entities.Notifications.OrderEmail>(command);
        }, cancellationToken);
    }

    public async Task CompleteAsync(Guid id, Guid leaseToken, byte status, DateTime nextAttemptAt, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.OrderEmailsComplete, parameters: new { Id = id, LeaseToken = leaseToken, Status = status, NextAttemptAt = nextAttemptAt }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<bool> RetryFailedAsync(Guid id, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.OrderEmailsRetryFailed, parameters: new { Id = id, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Notifications.OrderEmail>> GetRecentAsync(int take, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.OrderEmailsGetRecent, parameters: new { Take = take }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Notifications.OrderEmail>(command)).AsList();
        }, cancellationToken);
    }
}
