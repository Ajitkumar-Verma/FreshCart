using Entities = FreshCart.Common.Entities;
using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using FreshCart.Common.Contracts;

namespace FreshCart.Repository.Shopping;

public class LoyaltyRepository : ILoyaltyRepository
{
    public async Task<long> GetBalanceAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<long>(
            StoredProcedures.LoyaltyBalance,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Shopping.LoyaltyLedger>> GetLedgerAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Shopping.LoyaltyLedger>(
            StoredProcedures.LoyaltyLedger,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Shopping.LoyaltyOrderState?> GetOrderStateAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.LoyaltyOrderState>(
            StoredProcedures.LoyaltyState,
            new
            {
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Guid>> GetDueAsync(IUnitOfWork unitOfWork, DateTime now, Guid? userId)
    {
        return (await unitOfWork.Connection.QueryAsync<Guid>(
            StoredProcedures.LoyaltyDue,
            new
            {
                Now = now,
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Shopping.LoyaltyShopSettings?> GetShopAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.LoyaltyShopSettings>(
            StoredProcedures.LoyaltyShopGet,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task AppendAsync(IUnitOfWork unitOfWork, Entities.Shopping.LoyaltyLedger entry, Guid? actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.LoyaltyAppend,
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
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task TrackAsync(IUnitOfWork unitOfWork, Guid id, Guid orderId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.LoyaltyTrack,
            new
            {
                Id = id,
                OrderId = orderId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task SetNextCheckAsync(IUnitOfWork unitOfWork, Guid orderId, DateTime nextCheckOn)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.LoyaltyNextCheck,
            new
            {
                OrderId = orderId,
                NextCheckOn = nextCheckOn
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateShopAsync(IUnitOfWork unitOfWork, Guid id, Guid shopId, bool enabled, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.LoyaltyShopCreate,
            new
            {
                Id = id,
                ShopId = shopId,
                Enabled = enabled,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateShopAsync(IUnitOfWork unitOfWork, Guid shopId, bool enabled, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.LoyaltyShopUpdate,
            new
            {
                ShopId = shopId,
                Enabled = enabled,
                ActorUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public Task<PageResult<Entities.Shopping.LoyaltyLedgerPageRecord>> GetLedgerPageAsync(IUnitOfWork unitOfWork, Guid userId, PageArguments page, string? entryType)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Shopping.LoyaltyLedgerPageRecord>(unitOfWork, StoredProcedures.LoyaltyLedgerGetPage, page, new { UserId = userId, EntryType = entryType });
    }
}
