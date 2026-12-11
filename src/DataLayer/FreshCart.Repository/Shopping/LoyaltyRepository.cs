using Entities = FreshCart.Common.Entities;
using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;

namespace FreshCart.Repository.Shopping;
public sealed class LoyaltyRepository(IUnitOfWork unitOfWork) : ILoyaltyRepository
{
    public async Task<long> GetBalanceAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return await connection.QuerySingleAsync<long>(new CommandDefinition(
            commandText: StoredProcedure.LoyaltyBalance,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ));
    }

    public async Task<IReadOnlyList<Entities.Shopping.LoyaltyLedger>> GetLedgerAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return (await connection.QueryAsync<Entities.Shopping.LoyaltyLedger>(new CommandDefinition(
            commandText: StoredProcedure.LoyaltyLedger,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ))).AsList();
    }

    public async Task<Entities.Shopping.LoyaltyOrderState?> GetOrderStateAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return await connection.QuerySingleOrDefaultAsync<Entities.Shopping.LoyaltyOrderState>(new CommandDefinition(
            commandText: StoredProcedure.LoyaltyState,
            parameters: new
            {
                OrderId = orderId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ));
    }

    public async Task<IReadOnlyList<Guid>> GetDueAsync(DateTime now, Guid? userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return (await connection.QueryAsync<Guid>(new CommandDefinition(
            commandText: StoredProcedure.LoyaltyDue,
            parameters: new
            {
                Now = now,
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ))).AsList();
    }

    public async Task<Entities.Shopping.LoyaltyShopSettings?> GetShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return await connection.QuerySingleOrDefaultAsync<Entities.Shopping.LoyaltyShopSettings>(new CommandDefinition(
            commandText: StoredProcedure.LoyaltyShopGet,
            parameters: new
            {
                ShopId = shopId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ));
    }

    public Task AppendAsync(Entities.Shopping.LoyaltyLedger entry, Guid? actorUserId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.LoyaltyAppend, new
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
    }

    public Task TrackAsync(Guid id, Guid orderId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.LoyaltyTrack, new
        {
            Id = id,
            OrderId = orderId
        }, cancellationToken);
    }

    public Task SetNextCheckAsync(Guid orderId, DateTime nextCheckOn, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.LoyaltyNextCheck, new
        {
            OrderId = orderId,
            NextCheckOn = nextCheckOn
        }, cancellationToken);
    }

    public Task CreateShopAsync(Guid id, Guid shopId, bool enabled, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.LoyaltyShopCreate, new
        {
            Id = id,
            ShopId = shopId,
            Enabled = enabled,
            ActorUserId = actorUserId
        }, cancellationToken);
    }

    public Task UpdateShopAsync(Guid shopId, bool enabled, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.LoyaltyShopUpdate, new
        {
            ShopId = shopId,
            Enabled = enabled,
            ActorUserId = actorUserId
        }, cancellationToken);
    }

    private async Task WriteAsync(string procedure, object parameters, CancellationToken cancellationToken)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: procedure,
            parameters: parameters,
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );
        await connection.ExecuteAsync(command);
    }
}
