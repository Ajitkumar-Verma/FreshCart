using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using System.Data;

namespace FreshCart.Repository.Marketplace;
public sealed class ShopBranchRepository(IUnitOfWork unitOfWork) : IShopBranchRepository
{
    public async Task<IReadOnlyList<Entities.Marketplace.ShopBranch>> GetPublicAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopBranchGetPublic,
            parameters: new
            {
                ShopId = shopId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Marketplace.ShopBranch>(command)).AsList();
    }

    public async Task<Entities.Marketplace.ShopBranch?> GetByIdAsync(Guid shopId, Guid branchId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopBranchGetById,
            parameters: new
            {
                ShopId = shopId,
                BranchId = branchId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Marketplace.ShopBranch>(command);
    }

    public async Task<bool> CreateAsync(Entities.Marketplace.ShopBranch branch, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.MarketplaceShopBranchCreate,
            new
            {
                branch.Id,
                branch.ShopId,
                branch.Name,
                branch.AddressLine,
                branch.City,
                branch.PostalCode,
                branch.Latitude,
                branch.Longitude,
                branch.IsActive,
                CreatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> UpdateAsync(Entities.Marketplace.ShopBranch branch, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.MarketplaceShopBranchUpdate,
            new
            {
                branch.Id,
                branch.ShopId,
                branch.Name,
                branch.AddressLine,
                branch.City,
                branch.PostalCode,
                branch.Latitude,
                branch.Longitude,
                branch.IsActive,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SoftDeleteAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.MarketplaceShopBranchSoftDelete,
            new
            {
                ShopId = shopId,
                BranchId = branchId,
                DeletedBy = actorUserId
            },
            cancellationToken
        );
    }
}
