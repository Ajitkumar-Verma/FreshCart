using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using System.Data;

namespace FreshCart.Repository.Marketplace;
public class ShopBranchRepository : IShopBranchRepository
{
    public async Task<IReadOnlyList<Entities.Marketplace.ShopBranch>> GetPublicAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Marketplace.ShopBranch>(
            StoredProcedures.MarketplaceShopBranchGetPublic,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Marketplace.ShopBranch?> GetByIdAsync(IUnitOfWork unitOfWork, Guid shopId, Guid branchId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Marketplace.ShopBranch>(
            StoredProcedures.MarketplaceShopBranchGetById,
            new
            {
                ShopId = shopId,
                BranchId = branchId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopBranch branch, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceShopBranchCreate,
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
            }
        );
    }

    public async Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopBranch branch, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceShopBranchUpdate,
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
            }
        );
    }

    public async Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid shopId, Guid branchId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceShopBranchSoftDelete,
            new
            {
                ShopId = shopId,
                BranchId = branchId,
                DeletedBy = actorUserId
            }
        );
    }

    public Task<PageResult<Entities.Marketplace.ShopBranchPageRecord>> GetManagedPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId, bool? isActive)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Marketplace.ShopBranchPageRecord>(unitOfWork, StoredProcedures.MarketplaceShopBranchGetManagedPage, page, new { ShopId = shopId, IsActive = isActive });
    }
}
