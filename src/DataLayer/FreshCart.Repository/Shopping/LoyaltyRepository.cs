using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.Common.Shopping;
using FreshCart.IRepository.Shopping;

namespace FreshCart.Repository.Shopping;

public sealed class LoyaltyRepository(IUnitOfWork unitOfWork) : ILoyaltyRepository
{
    public Task<long> GetBalanceAsync(Guid userId, CancellationToken cancellationToken = default) => unitOfWork.WithConnectionAsync(
        (connection, transaction) => connection.QuerySingleAsync<long>(new CommandDefinition(
            commandText: StoredProcedure.Loyalty.Balance,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken)), cancellationToken);

    public Task<IReadOnlyList<LoyaltyEntry>> GetLedgerAsync(Guid userId, CancellationToken cancellationToken = default) => unitOfWork.WithConnectionAsync<IReadOnlyList<LoyaltyEntry>>(
        async (connection, transaction) => (await connection.QueryAsync<LoyaltyEntry>(new CommandDefinition(
            commandText: StoredProcedure.Loyalty.Ledger,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken))).AsList(), cancellationToken);

    public Task<LoyaltyOrderState?> GetOrderStateAsync(Guid orderId, CancellationToken cancellationToken = default) => unitOfWork.WithConnectionAsync(
        (connection, transaction) => connection.QuerySingleOrDefaultAsync<LoyaltyOrderState>(new CommandDefinition(
            commandText: StoredProcedure.Loyalty.State,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken)), cancellationToken);

    public Task<IReadOnlyList<Guid>> GetDueAsync(DateTime now, Guid? userId, CancellationToken cancellationToken = default) => unitOfWork.WithConnectionAsync<IReadOnlyList<Guid>>(
        async (connection, transaction) => (await connection.QueryAsync<Guid>(new CommandDefinition(
            commandText: StoredProcedure.Loyalty.Due,
            parameters: new
            {
                Now = now,
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken))).AsList(), cancellationToken);

    public Task<LoyaltyShopSettings?> GetShopAsync(Guid shopId, CancellationToken cancellationToken = default) => unitOfWork.WithConnectionAsync(
        (connection, transaction) => connection.QuerySingleOrDefaultAsync<LoyaltyShopSettings>(new CommandDefinition(
            commandText: StoredProcedure.Loyalty.ShopGet,
            parameters: new
            {
                ShopId = shopId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken)), cancellationToken);

    public Task AppendAsync(LoyaltyEntry entry, Guid? actorUserId, CancellationToken cancellationToken = default) => WriteAsync(StoredProcedure.Loyalty.Append,
        new
            {
                entry.Id,
                entry.UserId,
                entry.OrderId,
                entry.OrderNumber,
                entry.Kind,
                entry.Points,
                entry.NoteCode,
                CreatedBy = actorUserId
            }, cancellationToken);
    public Task TrackAsync(Guid orderId, CancellationToken cancellationToken = default) => WriteAsync(StoredProcedure.Loyalty.Track, new
            {
                OrderId = orderId
            }, cancellationToken);
    public Task SetNextCheckAsync(Guid orderId, DateTime nextCheckOn, CancellationToken cancellationToken = default) => WriteAsync(StoredProcedure.Loyalty.NextCheck, new
            {
                OrderId = orderId,
                NextCheckOn = nextCheckOn
            }, cancellationToken);
    public Task CreateShopAsync(Guid shopId, bool enabled, Guid actorUserId, CancellationToken cancellationToken = default) => WriteAsync(StoredProcedure.Loyalty.ShopCreate, new
            {
                ShopId = shopId,
                Enabled = enabled,
                ActorUserId = actorUserId
            }, cancellationToken);
    public Task UpdateShopAsync(Guid shopId, bool enabled, Guid actorUserId, CancellationToken cancellationToken = default) => WriteAsync(StoredProcedure.Loyalty.ShopUpdate, new
            {
                ShopId = shopId,
                Enabled = enabled,
                ActorUserId = actorUserId
            }, cancellationToken);

    private async Task WriteAsync(string procedure, object parameters, CancellationToken cancellationToken)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: procedure,
            parameters: parameters,
                transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }
}
