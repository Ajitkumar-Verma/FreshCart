using Entities = FreshCart.Common.Entities;
using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;

namespace FreshCart.Repository.Shopping;

public class ProductAlertRepository : IProductAlertRepository
{
    public async Task<IReadOnlyList<Entities.Shopping.ProductAlert>> GetMineAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Shopping.ProductAlert>(
            StoredProcedures.ProductAlertsGetMine,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Shopping.ProductAlert?> GetStateAsync(IUnitOfWork unitOfWork, Guid variantId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.ProductAlert>(
            StoredProcedures.ProductAlertsGetState,
            new
            {
                ProductVariantId = variantId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Shopping.ProductAlert?> GetDueAsync(IUnitOfWork unitOfWork, DateTime now)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.ProductAlert>(
            StoredProcedures.ProductAlertsGetDue,
            new
            {
                Now = now
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateAsync(IUnitOfWork unitOfWork, Entities.Shopping.ProductAlert alert)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ProductAlertsCreate,
            new
            {
                alert.Id,
                alert.UserId,
                alert.ProductVariantId,
                alert.StockAlert,
                alert.PriceAlert,
                alert.TargetPrice,
                alert.LastPrice,
                alert.LastAvailable,
                alert.LastCurrencyCode
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateAsync(IUnitOfWork unitOfWork, Entities.Shopping.ProductAlert alert)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ProductAlertsUpdate,
            new
            {
                alert.Id,
                alert.UserId,
                alert.StockAlert,
                alert.PriceAlert,
                alert.TargetPrice,
                alert.LastPrice,
                alert.LastAvailable,
                alert.LastCurrencyCode
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task DeleteAsync(IUnitOfWork unitOfWork, Guid userId, Guid variantId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ProductAlertsDelete,
            new
            {
                UserId = userId,
                ProductVariantId = variantId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task DeleteAllAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ProductAlertsDeleteAll,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task ObserveAsync(IUnitOfWork unitOfWork, Entities.Shopping.ProductAlert alert, DateTime nextCheckOn, DateTime? notifiedOn)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ProductAlertsObserve,
            new
            {
                alert.Id,
                alert.LastPrice,
                alert.LastAvailable,
                alert.LastCurrencyCode,
                NextCheckOn = nextCheckOn,
                LastNotifiedOn = notifiedOn
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task NotifyAsync(IUnitOfWork unitOfWork, Guid id, Entities.Shopping.ProductAlert alert, string title, string message)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ProductAlertsNotify,
            new
            {
                Id = id,
                alert.UserId,
                alert.ProductId,
                Title = title,
                Message = message
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
