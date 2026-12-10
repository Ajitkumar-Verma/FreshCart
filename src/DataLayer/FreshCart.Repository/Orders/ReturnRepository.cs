using Entities = FreshCart.Common.Entities;
using Dapper;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;

namespace FreshCart.Repository.Orders;
public sealed class ReturnRepository(IUnitOfWork unitOfWork) : IReturnRepository
{
    public async Task<IReadOnlyList<Entities.Orders.ReturnEvent>> GetHistoryAsync(Guid returnId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReturnsHistory, parameters: new { ReturnId = returnId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Orders.ReturnEvent>(command)).AsList();
        }, cancellationToken);
    }

    public async Task CreateHistoryAsync(Guid id, Guid returnId, byte status, string? note, Guid? refundId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReturnsHistoryCreate, parameters: new { Id = id, ReturnId = returnId, Status = status, Note = note, RefundId = refundId, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<Entities.Orders.ReturnPolicyRecord?> GetPolicyAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReturnsPolicyGet, parameters: new { ShopId = shopId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<Entities.Orders.ReturnPolicyRecord>(command);
        }, cancellationToken);
    }

    public async Task<int> CreatePolicyAsync(Guid id, Guid shopId, string json, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReturnsPolicyCreate, parameters: new { Id = id, ShopId = shopId, PolicyJson = json, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<int> UpdatePolicyAsync(Guid shopId, string json, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReturnsPolicyUpdate, parameters: new { ShopId = shopId, PolicyJson = json, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Orders.ReturnItemContext>> GetItemsAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReturnsItems, parameters: new { OrderId = orderId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Orders.ReturnItemContext>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Orders.ReturnRecord>> GetByOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReturnsByOrder, parameters: new { OrderId = orderId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Orders.ReturnRecord>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Orders.ReturnRecord>> GetByShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReturnsByShop, parameters: new { ShopId = shopId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Orders.ReturnRecord>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Orders.ReturnRecord?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReturnsGet, parameters: new { Id = id }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<Entities.Orders.ReturnRecord>(command);
        }, cancellationToken);
    }

    public async Task<int> CreateAsync(Entities.Orders.ReturnRecord item, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReturnsCreate, parameters: new { item.Id, item.OrderId, item.ShopOrderId, item.OrderItemId, item.Quantity, item.EstimatedRefund, item.Reason, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<int> UpdateAsync(Guid id, byte status, string? note, Guid? refundId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.ReturnsUpdate, parameters: new { Id = id, Status = status, Note = note, RefundId = refundId, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.ExecuteAsync(command);
        }, cancellationToken);
    }
}
