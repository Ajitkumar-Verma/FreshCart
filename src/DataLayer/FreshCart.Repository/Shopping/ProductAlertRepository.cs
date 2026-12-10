using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.Common.Shopping;
using FreshCart.IRepository.Shopping;

namespace FreshCart.Repository.Shopping;
public sealed class ProductAlertRepository(IUnitOfWork unitOfWork) : IProductAlertRepository
{
    public Task<IReadOnlyList<ProductAlert>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync<IReadOnlyList<ProductAlert>>(async (connection, transaction) => (await connection.QueryAsync<ProductAlert>(new CommandDefinition(commandText: ProductAlertsProcedures.GetMine, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken))).AsList(), cancellationToken);
    }

    public Task<ProductAlert?> GetStateAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleOrDefaultAsync<ProductAlert>(new CommandDefinition(commandText: ProductAlertsProcedures.GetState, parameters: new { ProductVariantId = variantId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);
    }

    public Task<ProductAlert?> GetDueAsync(DateTime now, CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleOrDefaultAsync<ProductAlert>(new CommandDefinition(commandText: ProductAlertsProcedures.GetDue, parameters: new { Now = now }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);
    }

    public Task CreateAsync(ProductAlert alert, CancellationToken cancellationToken = default)
    {
        return WriteAsync(ProductAlertsProcedures.Create, new { alert.Id, alert.UserId, alert.ProductVariantId, alert.StockAlert, alert.PriceAlert, alert.TargetPrice, alert.LastPrice, alert.LastAvailable, alert.LastCurrencyCode }, cancellationToken);
    }

    public Task UpdateAsync(ProductAlert alert, CancellationToken cancellationToken = default)
    {
        return WriteAsync(ProductAlertsProcedures.Update, new { alert.Id, alert.UserId, alert.StockAlert, alert.PriceAlert, alert.TargetPrice, alert.LastPrice, alert.LastAvailable, alert.LastCurrencyCode }, cancellationToken);
    }

    public Task DeleteAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(ProductAlertsProcedures.Delete, new { UserId = userId, ProductVariantId = variantId }, cancellationToken);
    }

    public Task DeleteAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return WriteAsync(ProductAlertsProcedures.DeleteAll, new { UserId = userId }, cancellationToken);
    }

    public Task ObserveAsync(ProductAlert alert, DateTime nextCheckOn, DateTime? notifiedOn, CancellationToken cancellationToken = default)
    {
        return WriteAsync(ProductAlertsProcedures.Observe, new { alert.Id, alert.LastPrice, alert.LastAvailable, alert.LastCurrencyCode, NextCheckOn = nextCheckOn, LastNotifiedOn = notifiedOn }, cancellationToken);
    }

    public Task NotifyAsync(Guid id, ProductAlert alert, string title, string message, CancellationToken cancellationToken = default)
    {
        return WriteAsync(ProductAlertsProcedures.Notify, new { Id = id, alert.UserId, alert.ProductId, Title = title, Message = message }, cancellationToken);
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
