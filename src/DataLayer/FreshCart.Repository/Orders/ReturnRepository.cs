using Dapper;
using System.Data;
using FreshCart.Common.Orders;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Orders;

namespace FreshCart.Repository.Orders;
public sealed class ReturnRepository(IUnitOfWork unitOfWork) : IReturnRepository
{
    public async Task<IReadOnlyList<ReturnEvent>> GetHistoryAsync(Guid returnId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: ReturnsProcedures.History, parameters: new { ReturnId = returnId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<ReturnEvent>(command)).AsList();
        }, cancellationToken);
    }

    public async Task CreateHistoryAsync(Guid id, Guid returnId, byte status, string? note, Guid? refundId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: ReturnsProcedures.HistoryCreate, parameters: new { Id = id, ReturnId = returnId, Status = status, Note = note, RefundId = refundId, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<ReturnPolicyRecord?> GetPolicyAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: ReturnsProcedures.PolicyGet, parameters: new { ShopId = shopId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<ReturnPolicyRecord>(command);
        }, cancellationToken);
    }

    public async Task<int> CreatePolicyAsync(Guid id, Guid shopId, string json, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: ReturnsProcedures.PolicyCreate, parameters: new { Id = id, ShopId = shopId, PolicyJson = json, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<int> UpdatePolicyAsync(Guid shopId, string json, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: ReturnsProcedures.PolicyUpdate, parameters: new { ShopId = shopId, PolicyJson = json, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<ReturnItemContext>> GetItemsAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: ReturnsProcedures.Items, parameters: new { OrderId = orderId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<ReturnItemContext>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<ReturnRecord>> GetByOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: ReturnsProcedures.ByOrder, parameters: new { OrderId = orderId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<ReturnRecord>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<ReturnRecord>> GetByShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: ReturnsProcedures.ByShop, parameters: new { ShopId = shopId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<ReturnRecord>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<ReturnRecord?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: ReturnsProcedures.Get, parameters: new { Id = id }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleOrDefaultAsync<ReturnRecord>(command);
        }, cancellationToken);
    }

    public async Task<int> CreateAsync(ReturnRecord item, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: ReturnsProcedures.Create, parameters: new { item.Id, item.OrderId, item.ShopOrderId, item.OrderItemId, item.Quantity, item.EstimatedRefund, item.Reason, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<int> UpdateAsync(Guid id, byte status, string? note, Guid? refundId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: ReturnsProcedures.Update, parameters: new { Id = id, Status = status, Note = note, RefundId = refundId, ActorUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.ExecuteAsync(command);
        }, cancellationToken);
    }
}
