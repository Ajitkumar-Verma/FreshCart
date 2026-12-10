using FreshCart.Common.Entities.Shopping;
using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.Common.Shopping;
using FreshCart.IRepository.Shopping;

namespace FreshCart.Repository.Shopping;
public sealed class LoyaltyRepository(IUnitOfWork unitOfWork) : ILoyaltyRepository
{
    public Task<long> GetBalanceAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleAsync<long>(new CommandDefinition(commandText: LoyaltyProcedures.Balance, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);
    }

    public Task<IReadOnlyList<LoyaltyLedgerEntity>> GetLedgerAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync<IReadOnlyList<LoyaltyLedgerEntity>>(async (connection, transaction) => (await connection.QueryAsync<LoyaltyLedgerEntity>(new CommandDefinition(commandText: LoyaltyProcedures.Ledger, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken))).AsList(), cancellationToken);
    }

    public Task<LoyaltyOrderState?> GetOrderStateAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleOrDefaultAsync<LoyaltyOrderState>(new CommandDefinition(commandText: LoyaltyProcedures.State, parameters: new { OrderId = orderId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);
    }

    public Task<IReadOnlyList<Guid>> GetDueAsync(DateTime now, Guid? userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync<IReadOnlyList<Guid>>(async (connection, transaction) => (await connection.QueryAsync<Guid>(new CommandDefinition(commandText: LoyaltyProcedures.Due, parameters: new { Now = now, UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken))).AsList(), cancellationToken);
    }

    public Task<LoyaltyShopSettings?> GetShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleOrDefaultAsync<LoyaltyShopSettings>(new CommandDefinition(commandText: LoyaltyProcedures.ShopGet, parameters: new { ShopId = shopId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);
    }

    public Task AppendAsync(LoyaltyLedgerEntity entry, Guid? actorUserId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(LoyaltyProcedures.Append, new { entry.Id, entry.UserId, entry.OrderId, entry.OrderNumber, entry.Kind, entry.Points, entry.NoteCode, CreatedBy = actorUserId }, cancellationToken);
    }

    public Task TrackAsync(Guid id, Guid orderId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(LoyaltyProcedures.Track, new { Id = id, OrderId = orderId }, cancellationToken);
    }

    public Task SetNextCheckAsync(Guid orderId, DateTime nextCheckOn, CancellationToken cancellationToken = default)
    {
        return WriteAsync(LoyaltyProcedures.NextCheck, new { OrderId = orderId, NextCheckOn = nextCheckOn }, cancellationToken);
    }

    public Task CreateShopAsync(Guid id, Guid shopId, bool enabled, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(LoyaltyProcedures.ShopCreate, new { Id = id, ShopId = shopId, Enabled = enabled, ActorUserId = actorUserId }, cancellationToken);
    }

    public Task UpdateShopAsync(Guid shopId, bool enabled, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(LoyaltyProcedures.ShopUpdate, new { ShopId = shopId, Enabled = enabled, ActorUserId = actorUserId }, cancellationToken);
    }

    private async Task WriteAsync(string procedure, object parameters, CancellationToken cancellationToken)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: procedure, parameters: parameters, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }
}
