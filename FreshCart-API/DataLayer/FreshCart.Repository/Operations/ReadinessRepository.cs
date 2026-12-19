using Entities = FreshCart.Common.Entities;
using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Operations;

namespace FreshCart.Repository.Operations;
public sealed class ReadinessRepository : IReadinessRepository
{
    public Task<bool> CanConnectAsync(IUnitOfWork unitOfWork)
    {
        return Task.FromResult(unitOfWork.Connection.State == ConnectionState.Open);
    }

    public async Task<bool> IsSchemaReadyAsync(IUnitOfWork unitOfWork)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.OperationsSchemaReadiness,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> AreIdentityIndexesReadyAsync(IUnitOfWork unitOfWork)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.OperationsIndexReadiness,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Operations.ShopReadiness> GetShopAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<Entities.Operations.ShopReadiness>(
            StoredProcedures.OperationsShopReadiness,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
