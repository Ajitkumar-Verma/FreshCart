using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;

namespace FreshCart.Repository.Orders;
public sealed class ReturnRepository : IReturnRepository
{
    public async Task<IReadOnlyList<Entities.Orders.ReturnEvent>> GetHistoryAsync(IUnitOfWork unitOfWork, Guid returnId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.ReturnEvent>(
            StoredProcedures.ReturnsHistory,
            new
            {
                ReturnId = returnId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task CreateHistoryAsync(IUnitOfWork unitOfWork, Guid id, Guid returnId, byte status, string? note, Guid? refundId, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ReturnsHistoryCreate,
            new
            {
                Id = id,
                ReturnId = returnId,
                Status = status,
                Note = note,
                RefundId = refundId,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Orders.ReturnPolicyRecord?> GetPolicyAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.ReturnPolicyRecord>(
            StoredProcedures.ReturnsPolicyGet,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreatePolicyAsync(IUnitOfWork unitOfWork, Guid id, Guid shopId, string json, Guid actorUserId)
    {
        return await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ReturnsPolicyCreate,
            new
            {
                Id = id,
                ShopId = shopId,
                PolicyJson = json,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> UpdatePolicyAsync(IUnitOfWork unitOfWork, Guid shopId, string json, Guid actorUserId)
    {
        return await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ReturnsPolicyUpdate,
            new
            {
                ShopId = shopId,
                PolicyJson = json,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Orders.ReturnItemContext>> GetItemsAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.ReturnItemContext>(
            StoredProcedures.ReturnsItems,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Orders.ReturnRecord>> GetByOrderAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.ReturnRecord>(
            StoredProcedures.ReturnsByOrder,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public Task<PageResult<Entities.Orders.ReturnPageRecord>> GetShopPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId, byte? status)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Orders.ReturnPageRecord>(unitOfWork, StoredProcedures.ReturnGetShopPage, page, new { ShopId = shopId, Status = status });
    }

    public async Task<IReadOnlyList<Entities.Orders.ReturnRecord>> GetByShopAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Orders.ReturnRecord>(
            StoredProcedures.ReturnsByShop,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Orders.ReturnRecord?> GetAsync(IUnitOfWork unitOfWork, Guid id)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Orders.ReturnRecord>(
            StoredProcedures.ReturnsGet,
            new
            {
                Id = id
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> CreateAsync(IUnitOfWork unitOfWork, Entities.Orders.ReturnRecord item, Guid actorUserId)
    {
        return await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ReturnsCreate,
            new
            {
                item.Id,
                item.OrderId,
                item.ShopOrderId,
                item.OrderItemId,
                item.Quantity,
                item.EstimatedRefund,
                item.Reason,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<int> UpdateAsync(IUnitOfWork unitOfWork, Guid id, byte status, string? note, Guid? refundId, Guid actorUserId)
    {
        return await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ReturnsUpdate,
            new
            {
                Id = id,
                Status = status,
                Note = note,
                RefundId = refundId,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
