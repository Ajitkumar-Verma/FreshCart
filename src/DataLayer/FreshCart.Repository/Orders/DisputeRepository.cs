using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using System.Data;

namespace FreshCart.Repository.Orders;
public sealed class DisputeRepository(IUnitOfWork unitOfWork) : IDisputeRepository
{
    public async Task<bool> ExistsForOrderAsync(Guid orderId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.DisputesExists, parameters: new { OrderId = orderId, UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Orders.OrderDispute> CreateAsync(Entities.Orders.OrderDispute dispute, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.DisputesCreate, parameters: new { dispute.Id, dispute.OrderId, dispute.RaisedByUserId, dispute.Reason, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<Entities.Orders.OrderDispute>(command);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderDispute>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.DisputesGetPending, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Orders.OrderDispute>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Orders.OrderDispute?> ResolveAsync(Guid disputeId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.DisputesResolve, parameters: new { DisputeId = disputeId, Status = status, Resolution = resolution, ResolvedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Orders.OrderDispute>(command);
        }, cancellationToken);
    }
}
