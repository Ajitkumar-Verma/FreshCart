using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using System.Data;

namespace FreshCart.Repository.Marketplace;
public sealed class ShopRepository(IUnitOfWork unitOfWork) : IShopRepository
{
    public async Task<IReadOnlyList<Entities.Marketplace.Shop>> GetApprovedAsync(CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopGetApproved,
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Marketplace.Shop>(command)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Marketplace.Shop>> GetManagedByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopGetManaged,
            parameters: new
            {
                UserId = userId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return (await connection.QueryAsync<Entities.Marketplace.Shop>(command)).AsList();
    }

    public async Task<Entities.Marketplace.Shop?> GetByIdAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopGetById,
            parameters: new
            {
                ShopId = shopId
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Marketplace.Shop>(command);
    }

    public async Task<Entities.Marketplace.Shop?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopGetBySlug,
            parameters: new
            {
                Slug = slug
            },
            transaction: transaction,
            commandType: CommandType.StoredProcedure,
            cancellationToken: cancellationToken
        );

        return await connection.QuerySingleOrDefaultAsync<Entities.Marketplace.Shop>(command);
    }

    public async Task<bool> CanManageAsync(Guid shopId, Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopCanManage,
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

    public async Task<bool> CanManageMembershipsAsync(Guid shopId, Guid userId, CancellationToken cancellationToken = default)
    {
        var connection = await unitOfWork.GetConnectionAsync(cancellationToken);
        var transaction = unitOfWork.Transaction;

        var command = new CommandDefinition(
            commandText: StoredProcedure.MarketplaceShopCanManageMemberships,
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

    public async Task<bool> CreateAsync(Entities.Marketplace.Shop shop, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.MarketplaceShopCreate,
            new
            {
                shop.Id,
                shop.Name,
                shop.Slug,
                shop.Description,
                shop.OwnerUserId,
                CreatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> UpdateAsync(Entities.Marketplace.Shop shop, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.MarketplaceShopUpdate,
            new
            {
                shop.Id,
                shop.Name,
                shop.Slug,
                shop.Description,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SetStatusAsync(Guid shopId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.MarketplaceShopSetStatus,
            new
            {
                ShopId = shopId,
                Status = status,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SetPlatformFeeAsync(Guid shopId, decimal platformFeePercent, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.MarketplaceShopSetPlatformFee,
            new
            {
                ShopId = shopId,
                PlatformFeePercent = platformFeePercent,
                UpdatedBy = actorUserId
            },
            cancellationToken
        );
    }

    public async Task<bool> SoftDeleteAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedure.MarketplaceShopSoftDelete,
            new
            {
                ShopId = shopId,
                DeletedBy = actorUserId
            },
            cancellationToken
        );
    }
}
