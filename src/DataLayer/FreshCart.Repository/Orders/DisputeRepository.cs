using Dapper;
using FreshCart.Common.Orders;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using System.Data;

namespace FreshCart.Repository.Orders;

public sealed class DisputeRepository(IUnitOfWork unitOfWork) : IDisputeRepository
{
    public async Task<bool> ExistsForOrderAsync(Guid orderId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Disputes.Exists,
                    parameters: new
                    {
                        OrderId = orderId,
                        UserId = userId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<bool>(command);
            }, cancellationToken);
    }

    public async Task<OrderDispute> CreateAsync(OrderDispute dispute, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Disputes.Create,
                    parameters: new
                    {
                        dispute.Id,
                        dispute.OrderId,
                        dispute.RaisedByUserId,
                        dispute.Reason,
                        CreatedBy = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<OrderDispute>(command);
            }, cancellationToken);
    }

    public async Task<IReadOnlyList<OrderDispute>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Disputes.GetPending,
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return (await connection.QueryAsync<OrderDispute>(command)).AsList();
            }, cancellationToken);
    }

    public async Task<OrderDispute?> ResolveAsync(Guid disputeId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Disputes.Resolve,
                    parameters: new
                    {
                        DisputeId = disputeId,
                        Status = status,
                        Resolution = resolution,
                        ResolvedBy = actorUserId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleOrDefaultAsync<OrderDispute>(command);
            }, cancellationToken);
    }
}
