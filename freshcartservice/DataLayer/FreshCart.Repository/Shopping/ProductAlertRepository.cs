using Entities = FreshCart.Common.Entities;
using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;

namespace FreshCart.Repository.Shopping;
public sealed class ProductAlertRepository(IUnitOfWork unitOfWork) : IProductAlertRepository
{
    public async Task<IReadOnlyList<Entities.Shopping.ProductAlert>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return (await connection.QueryAsync<Entities.Shopping.ProductAlert>(new CommandDefinition(
            commandText: StoredProcedure.ProductAlertsGetMine,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ))).AsList();
    }

    public async Task<Entities.Shopping.ProductAlert?> GetStateAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return await connection.QuerySingleOrDefaultAsync<Entities.Shopping.ProductAlert>(new CommandDefinition(
            commandText: StoredProcedure.ProductAlertsGetState,
            parameters: new
            {
                ProductVariantId = variantId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ));
    }

    public async Task<Entities.Shopping.ProductAlert?> GetDueAsync(DateTime now, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        return await connection.QuerySingleOrDefaultAsync<Entities.Shopping.ProductAlert>(new CommandDefinition(
            commandText: StoredProcedure.ProductAlertsGetDue,
            parameters: new
            {
                Now = now
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        ));
    }

    public Task CreateAsync(Entities.Shopping.ProductAlert alert, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ProductAlertsCreate, new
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
        }, cancellationToken);
    }

    public Task UpdateAsync(Entities.Shopping.ProductAlert alert, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ProductAlertsUpdate, new
        {
            alert.Id,
            alert.UserId,
            alert.StockAlert,
            alert.PriceAlert,
            alert.TargetPrice,
            alert.LastPrice,
            alert.LastAvailable,
            alert.LastCurrencyCode
        }, cancellationToken);
    }

    public Task DeleteAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ProductAlertsDelete, new
        {
            UserId = userId,
            ProductVariantId = variantId
        }, cancellationToken);
    }

    public Task DeleteAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ProductAlertsDeleteAll, new
        {
            UserId = userId
        }, cancellationToken);
    }

    public Task ObserveAsync(Entities.Shopping.ProductAlert alert, DateTime nextCheckOn, DateTime? notifiedOn, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ProductAlertsObserve, new
        {
            alert.Id,
            alert.LastPrice,
            alert.LastAvailable,
            alert.LastCurrencyCode,
            NextCheckOn = nextCheckOn,
            LastNotifiedOn = notifiedOn
        }, cancellationToken);
    }

    public Task NotifyAsync(Guid id, Entities.Shopping.ProductAlert alert, string title, string message, CancellationToken cancellationToken = default)
    {
        return WriteAsync(StoredProcedure.ProductAlertsNotify, new
        {
            Id = id,
            alert.UserId,
            alert.ProductId,
            Title = title,
            Message = message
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
