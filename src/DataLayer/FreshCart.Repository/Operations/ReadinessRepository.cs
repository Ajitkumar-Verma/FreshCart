using Entities = FreshCart.Common.Entities;
using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Operations;

namespace FreshCart.Repository.Operations;
public sealed class ReadinessRepository(IUnitOfWork unitOfWork) : IReadinessRepository
{
    public Task<bool> CanConnectAsync(CancellationToken cancellationToken = default)
    {
        return unitOfWork.WithConnectionAsync((connection, transaction) => Task.FromResult(connection.State == ConnectionState.Open), cancellationToken);
    }

    public async Task<bool> IsSchemaReadyAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.OperationsSchemaReadiness, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task<bool> AreIdentityIndexesReadyAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.OperationsIndexReadiness, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Operations.ShopReadiness> GetShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.OperationsShopReadiness, parameters: new { ShopId = shopId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<Entities.Operations.ShopReadiness>(command);
        }, cancellationToken);
    }
}
