using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using System.Data;

namespace FreshCart.Repository.Orders;
public sealed class RefundRepository : IRefundRepository
{
    public async Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetByOrderAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.RefundRecord>(
            StoredProcedures.RefundsGetByOrder,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Orders.RefundRecord?> GetByIdAsync(IUnitOfWork unitOfWork, Guid refundId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.RefundRecord>(
            StoredProcedures.RefundsGetById,
            new
            {
                RefundId = refundId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public Task<PageResult<Entities.Orders.RefundPageRecord>> GetPendingPageAsync(IUnitOfWork unitOfWork, PageArguments page)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Orders.RefundPageRecord>(unitOfWork, StoredProcedures.RefundGetPendingPage, page);
    }

    public async Task<IReadOnlyList<Entities.Orders.RefundRecord>> GetPendingAsync(IUnitOfWork unitOfWork)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.RefundRecord>(
            StoredProcedures.RefundsGetPending,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<decimal> GetReservedAmountAsync(IUnitOfWork unitOfWork, Guid paymentId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<decimal>(
            StoredProcedures.RefundsGetReservedAmount,
            new
            {
                PaymentId = paymentId,
                RejectedStatus = RefundStatuses.Rejected
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<decimal> GetCompletedAmountAsync(IUnitOfWork unitOfWork, Guid paymentId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<decimal>(
            StoredProcedures.RefundsGetCompletedAmount,
            new
            {
                PaymentId = paymentId,
                CompletedStatus = RefundStatuses.Completed
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Orders.RefundRecord refund, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.RefundsCreate,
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
            }
        );
    }

    public async Task<bool> SettleAsync(IUnitOfWork unitOfWork, Guid refundId, byte status, string? gatewayReference, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.RefundsSettle,
            new
            {
                RefundId = refundId,
                Status = status,
                PendingStatus = RefundStatuses.Pending,
                GatewayReference = gatewayReference,
                UpdatedBy = actorUserId
            }
        );
    }
}
