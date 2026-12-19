using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using System.Data;
using FreshCart.Common.Contracts;

namespace FreshCart.Repository.Marketplace;
public class ShopRepository : IShopRepository
{
    public async Task<IReadOnlyList<Entities.Marketplace.Shop>> GetApprovedAsync(IUnitOfWork unitOfWork)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Marketplace.Shop>(
            StoredProcedures.MarketplaceShopGetApproved,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Marketplace.Shop>> GetManagedByUserAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Marketplace.Shop>(
            StoredProcedures.MarketplaceShopGetManaged,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Marketplace.Shop?> GetByIdAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Marketplace.Shop>(
            StoredProcedures.MarketplaceShopGetById,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Entities.Marketplace.Shop?> GetBySlugAsync(IUnitOfWork unitOfWork, string slug)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Marketplace.Shop>(
            StoredProcedures.MarketplaceShopGetBySlug,
            new
            {
                Slug = slug
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CanManageAsync(IUnitOfWork unitOfWork, Guid shopId, Guid userId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.MarketplaceShopCanManage,
            new
            {
                ShopId = shopId,
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CanManageMembershipsAsync(IUnitOfWork unitOfWork, Guid shopId, Guid userId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.MarketplaceShopCanManageMemberships,
            new
            {
                ShopId = shopId,
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.Shop shop, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceShopCreate,
            new
            {
                shop.Id,
                shop.Name,
                shop.Slug,
                shop.Description,
                shop.OwnerUserId,
                CreatedBy = actorUserId
            }
        );
    }

    public async Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.Shop shop, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceShopUpdate,
            new
            {
                shop.Id,
                shop.Name,
                shop.Slug,
                shop.Description,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SetStatusAsync(IUnitOfWork unitOfWork, Guid shopId, byte status, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceShopSetStatus,
            new
            {
                ShopId = shopId,
                Status = status,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SetPlatformFeeAsync(IUnitOfWork unitOfWork, Guid shopId, decimal platformFeePercent, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceShopSetPlatformFee,
            new
            {
                ShopId = shopId,
                PlatformFeePercent = platformFeePercent,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid shopId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceShopSoftDelete,
            new
            {
                ShopId = shopId,
                DeletedBy = actorUserId
            }
        );
    }

    public Task<PageResult<Entities.Marketplace.ShopPageRecord>> GetApprovedPageAsync(IUnitOfWork unitOfWork, PageArguments page)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Marketplace.ShopPageRecord>(unitOfWork, StoredProcedures.MarketplaceShopGetApprovedPage, page);
    }

    public Task<PageResult<Entities.Marketplace.ManagedShopPageRecord>> GetManagedPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid userId, byte? status)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Marketplace.ManagedShopPageRecord>(unitOfWork, StoredProcedures.MarketplaceShopGetManagedPage, page, new { UserId = userId, Status = status });
    }
}
