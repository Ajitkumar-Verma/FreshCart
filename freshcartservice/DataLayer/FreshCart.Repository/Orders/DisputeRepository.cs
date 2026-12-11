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
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.DisputesExists,
            parameters: new
            {
                OrderId = orderId,
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleAsync<bool>(command);
    }

    public async Task<bool> CreateAsync(Entities.Orders.OrderDispute dispute, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.DisputesCreate,
            new
            {
                dispute.Id,
                dispute.OrderId,
                dispute.RaisedByUserId,
                dispute.Reason,
                CreatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderDispute>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.DisputesGetPending,
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.OrderDispute>(command)).AsList();
    }

    public async Task<bool> ResolveAsync(Guid disputeId, byte status, string? resolution, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.DisputesResolve,
            new
            {
                DisputeId = disputeId,
                Status = status,
                Resolution = resolution,
                ResolvedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<Entities.Orders.OrderDispute?> GetByIdAsync(Guid disputeId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.DisputesGetById,
            parameters: new
            {
                DisputeId = disputeId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Orders.OrderDispute>(command);
    }
}
