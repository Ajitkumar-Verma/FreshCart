using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;
using System.Data;

namespace FreshCart.Repository.Orders;
public sealed class DisputeRepository : IDisputeRepository
{
    public async Task<bool> ExistsForOrderAsync(IUnitOfWork unitOfWork, Guid orderId, Guid userId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.DisputesExists,
            new
            {
                OrderId = orderId,
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Orders.OrderDispute dispute, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.DisputesCreate,
            new
            {
                dispute.Id,
                dispute.OrderId,
                dispute.RaisedByUserId,
                dispute.Reason,
                CreatedBy = actorUserId
            }
        );
    }

    public Task<PageResult<Entities.Orders.DisputePageRecord>> GetPendingPageAsync(IUnitOfWork unitOfWork, PageArguments page)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Orders.DisputePageRecord>(unitOfWork, StoredProcedures.DisputeGetPendingPage, page);
    }

    public async Task<IReadOnlyList<Entities.Orders.OrderDispute>> GetPendingAsync(IUnitOfWork unitOfWork)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.OrderDispute>(
            StoredProcedures.DisputesGetPending,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<bool> ResolveAsync(IUnitOfWork unitOfWork, Guid disputeId, byte status, string? resolution, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.DisputesResolve,
            new
            {
                DisputeId = disputeId,
                Status = status,
                Resolution = resolution,
                ResolvedBy = actorUserId
            }
        );
    }

    public async Task<Entities.Orders.OrderDispute?> GetByIdAsync(IUnitOfWork unitOfWork, Guid disputeId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.OrderDispute>(
            StoredProcedures.DisputesGetById,
            new
            {
                DisputeId = disputeId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
