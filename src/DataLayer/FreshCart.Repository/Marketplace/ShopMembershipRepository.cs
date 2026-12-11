using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using System.Data;

namespace FreshCart.Repository.Marketplace;
public sealed class ShopMembershipRepository(IUnitOfWork unitOfWork) : IShopMembershipRepository
{
    public async Task<IReadOnlyList<Entities.Marketplace.ShopMemberCandidate>> SearchCandidatesAsync(Guid shopId, string query, int take, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopMembershipSearchCandidates,
            parameters: new
            {
                ShopId = shopId,
                Query = query,
                Take = take
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Marketplace.ShopMemberCandidate>(command)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Marketplace.ShopMembership>> GetByShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopMembershipGetByShop,
            parameters: new
            {
                ShopId = shopId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Marketplace.ShopMembership>(command)).AsList();
    }

    public async Task<Entities.Marketplace.ShopMembership?> GetByIdAsync(Guid shopId, Guid membershipId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopMembershipGetById,
            parameters: new
            {
                ShopId = shopId,
                MembershipId = membershipId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Marketplace.ShopMembership>(command);
    }

    public async Task<bool> ExistsAsync(Guid shopId, Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopMembershipExists,
            parameters: new
            {
                ShopId = shopId,
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleAsync<bool>(command);
    }

    public async Task<bool> CreateAsync(Entities.Marketplace.ShopMembership membership, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.MarketplaceShopMembershipCreate,
            new
            {
                membership.Id,
                membership.ShopId,
                membership.UserId,
                membership.RoleName,
                CreatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> UpdateAsync(Entities.Marketplace.ShopMembership membership, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.MarketplaceShopMembershipUpdate,
            new
            {
                membership.Id,
                membership.ShopId,
                membership.RoleName,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SoftDeleteAsync(Guid shopId, Guid membershipId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.MarketplaceShopMembershipSoftDelete,
            new
            {
                ShopId = shopId,
                MembershipId = membershipId,
                DeletedBy = actorUserId
            },
            cancellationToken
        );
    }
}
