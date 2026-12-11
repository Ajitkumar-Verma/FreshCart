using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using System.Data;

namespace FreshCart.Repository.Orders;
public sealed class RefundRepository(IUnitOfWork unitOfWork) : IRefundRepository
{
    public async Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetByOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.RefundsGetByOrder,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.RefundRecord>(command)).AsList();
    }

    public async Task<Entities.Orders.RefundRecord?> GetByIdAsync(Guid refundId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.RefundsGetById,
            parameters: new
            {
                RefundId = refundId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Orders.RefundRecord>(command);
    }

    public async Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetPendingAsync(CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.RefundsGetPending,
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Orders.RefundRecord>(command)).AsList();
    }

    public async Task<decimal> GetReservedAmountAsync(Guid paymentId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.RefundsGetReservedAmount,
            parameters: new
            {
                PaymentId = paymentId,
                RejectedStatus = RefundStatuses.Rejected
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleAsync<decimal>(command);
    }

    public async Task<decimal> GetCompletedAmountAsync(Guid paymentId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.RefundsGetCompletedAmount,
            parameters: new
            {
                PaymentId = paymentId,
                CompletedStatus = RefundStatuses.Completed
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleAsync<decimal>(command);
    }

    public async Task<bool> CreateAsync(Entities.Orders.RefundRecord refund, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.RefundsCreate,
            new
            {
                refund.Id,
                refund.PaymentId,
                refund.Amount,
                refund.Reason,
                refund.SourceKind,
                refund.Status,
                PendingStatus = RefundStatuses.Pending,
                CreatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SettleAsync(Guid refundId, byte status, string? gatewayReference, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.RefundsSettle,
            new
            {
                RefundId = refundId,
                Status = status,
                PendingStatus = RefundStatuses.Pending,
                GatewayReference = gatewayReference,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }
}
