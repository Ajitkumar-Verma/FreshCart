using System.Data;
using Dapper;
using FreshCart.Common.Operations;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Operations;

namespace FreshCart.Repository.Operations;

public sealed class ReadinessRepository(IUnitOfWork unitOfWork) : IReadinessRepository
{
    public Task<bool> CanConnectAsync(CancellationToken cancellationToken = default) => unitOfWork.WithConnectionAsync((connection, transaction) => Task.FromResult(connection.State == ConnectionState.Open), cancellationToken);

    public async Task<bool> IsSchemaReadyAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Operations.SchemaReadiness,
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<bool>(command);
            }, cancellationToken);
    }

    public async Task<bool> AreIdentityIndexesReadyAsync(CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Operations.IndexReadiness,
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<bool>(command);
            }, cancellationToken);
    }

    public async Task<ShopReadiness> GetShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(
            (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: StoredProcedure.Operations.ShopReadiness,
                    parameters: new
                    {
                        ShopId = shopId
                    },
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                return connection.QuerySingleAsync<ShopReadiness>(command);
            }, cancellationToken);
    }
}
