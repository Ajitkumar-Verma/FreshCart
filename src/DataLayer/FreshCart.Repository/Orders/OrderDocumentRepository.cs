using Dapper;
using FreshCart.Common.Orders;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using System.Data;

namespace FreshCart.Repository.Orders;

public sealed class OrderDocumentRepository(IUnitOfWork unitOfWork) : IOrderDocumentRepository
{
    public async Task<string?> GetSnapshotAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.OrderDocuments.DocumentGet,
                    parameters: new
                    {
                        OrderId = orderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.QuerySingleOrDefaultAsync<string>(command);
            }, cancellationToken);
    }

    public async Task CreateSnapshotAsync(Guid id, Guid orderId, string snapshotJson, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.OrderDocuments.DocumentCreate,
                    parameters: new
                    {
                        Id = id,
                        OrderId = orderId,
                        SnapshotJson = snapshotJson,
                        CreatedBy = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }, cancellationToken);
    }

    public async Task<OrderRecipient?> GetRecipientAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.OrderDocuments.RecipientGet,
                    parameters: new
                    {
                        OrderId = orderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return await connection.QuerySingleOrDefaultAsync<OrderRecipient>(command);
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<OrderTimelineEntry>> GetTimelineAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.OrderDocuments.TimelineGet,
                    parameters: new
                    {
                        OrderId = orderId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<OrderTimelineEntry>(command)).AsList();
            }, cancellationToken);
    }

}

