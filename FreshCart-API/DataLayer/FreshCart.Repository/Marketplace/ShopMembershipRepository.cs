using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using System.Data;

namespace FreshCart.Repository.Marketplace;
public class ShopMembershipRepository : IShopMembershipRepository
{
    public async Task<IReadOnlyList<Entities.Marketplace.ShopMemberCandidate>> SearchCandidatesAsync(IUnitOfWork unitOfWork, Guid shopId, string query, int take)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Marketplace.ShopMemberCandidate>(
            StoredProcedures.MarketplaceShopMembershipSearchCandidates,
            new
            {
                ShopId = shopId,
                Query = query,
                Take = take
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Marketplace.ShopMembership>> GetByShopAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Marketplace.ShopMembership>(
            StoredProcedures.MarketplaceShopMembershipGetByShop,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Marketplace.ShopMembership?> GetByIdAsync(IUnitOfWork unitOfWork, Guid shopId, Guid membershipId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Marketplace.ShopMembership>(
            StoredProcedures.MarketplaceShopMembershipGetById,
            new
            {
                ShopId = shopId,
                MembershipId = membershipId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ExistsAsync(IUnitOfWork unitOfWork, Guid shopId, Guid userId)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.MarketplaceShopMembershipExists,
            new
            {
                ShopId = shopId,
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopMembership membership, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceShopMembershipCreate,
            new
            {
                membership.Id,
                membership.ShopId,
                membership.UserId,
                membership.RoleName,
                CreatedBy = actorUserId
            }
        );
    }

    public async Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopMembership membership, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceShopMembershipUpdate,
            new
            {
                membership.Id,
                membership.ShopId,
                membership.RoleName,
                UpdatedBy = actorUserId
            }
        );
    }

    public async Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid shopId, Guid membershipId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.MarketplaceShopMembershipSoftDelete,
            new
            {
                ShopId = shopId,
                MembershipId = membershipId,
                DeletedBy = actorUserId
            }
        );
    }

    public Task<PageResult<Entities.Marketplace.ShopMembershipPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Marketplace.ShopMembershipPageRecord>(unitOfWork, StoredProcedures.MarketplaceShopMembershipGetPage, page, new { ShopId = shopId });
    }
}
