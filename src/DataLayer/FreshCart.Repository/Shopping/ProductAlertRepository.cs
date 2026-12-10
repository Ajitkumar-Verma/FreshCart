using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.Common.Shopping;
using FreshCart.IRepository.Shopping;

namespace FreshCart.Repository.Shopping;

public sealed class ProductAlertRepository(IUnitOfWork unitOfWork) : IProductAlertRepository
{
    public Task<IReadOnlyList<ProductAlert>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default) =>
        unitOfWork.WithConnectionAsync<IReadOnlyList<ProductAlert>>(async (connection, transaction) =>
            (await connection.QueryAsync<ProductAlert>(new CommandDefinition(
                commandText: StoredProcedure.ProductAlerts.GetMine, parameters: new { UserId = userId },
                transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken))).AsList(), cancellationToken);

    public Task<ProductAlert?> GetStateAsync(Guid variantId, CancellationToken cancellationToken = default) =>
        unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleOrDefaultAsync<ProductAlert>(new CommandDefinition(
            commandText: StoredProcedure.ProductAlerts.GetState, parameters: new { ProductVariantId = variantId },
            transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);

    public Task<ProductAlert?> GetDueAsync(DateTime now, CancellationToken cancellationToken = default) =>
        unitOfWork.WithConnectionAsync((connection, transaction) => connection.QuerySingleOrDefaultAsync<ProductAlert>(new CommandDefinition(
            commandText: StoredProcedure.ProductAlerts.GetDue, parameters: new { Now = now },
            transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken)), cancellationToken);

    public Task CreateAsync(ProductAlert alert, CancellationToken cancellationToken = default) => WriteAsync(StoredProcedure.ProductAlerts.Create,
        new { alert.Id, alert.UserId, alert.ProductVariantId, alert.StockAlert, alert.PriceAlert, alert.TargetPrice, alert.LastPrice, alert.LastAvailable, alert.LastCurrencyCode }, cancellationToken);

    public Task UpdateAsync(ProductAlert alert, CancellationToken cancellationToken = default) => WriteAsync(StoredProcedure.ProductAlerts.Update,
        new { alert.Id, alert.UserId, alert.StockAlert, alert.PriceAlert, alert.TargetPrice, alert.LastPrice, alert.LastAvailable, alert.LastCurrencyCode }, cancellationToken);

    public Task DeleteAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default) => WriteAsync(StoredProcedure.ProductAlerts.Delete,
        new { UserId = userId, ProductVariantId = variantId }, cancellationToken);

    public Task DeleteAllAsync(Guid userId, CancellationToken cancellationToken = default) => WriteAsync(StoredProcedure.ProductAlerts.DeleteAll, new { UserId = userId }, cancellationToken);

    public Task ObserveAsync(ProductAlert alert, DateTime nextCheckOn, DateTime? notifiedOn, CancellationToken cancellationToken = default) => WriteAsync(StoredProcedure.ProductAlerts.Observe,
        new { alert.Id, alert.LastPrice, alert.LastAvailable, alert.LastCurrencyCode, NextCheckOn = nextCheckOn, LastNotifiedOn = notifiedOn }, cancellationToken);

    public Task NotifyAsync(Guid id, ProductAlert alert, string title, string message, CancellationToken cancellationToken = default) => WriteAsync(StoredProcedure.ProductAlerts.Notify,
        new { Id = id, alert.UserId, alert.ProductId, Title = title, Message = message }, cancellationToken);

    private async Task WriteAsync(string procedure, object parameters, CancellationToken cancellationToken)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(
                commandText: procedure, parameters: parameters, transaction: transaction,
                commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }
}
