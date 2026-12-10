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
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopGetApproved, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Marketplace.Shop>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Marketplace.Shop>> GetManagedByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopGetManaged, parameters: new { UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Marketplace.Shop>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Marketplace.Shop?> GetByIdAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopGetById, parameters: new { ShopId = shopId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Marketplace.Shop>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Marketplace.Shop?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopGetBySlug, parameters: new { Slug = slug }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Marketplace.Shop>(command);
        }, cancellationToken);
    }

    public async Task<bool> CanManageAsync(Guid shopId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopCanManage, parameters: new { ShopId = shopId, UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task<bool> CanManageMembershipsAsync(Guid shopId, Guid userId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopCanManageMemberships, parameters: new { ShopId = shopId, UserId = userId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Marketplace.Shop> CreateAsync(Entities.Marketplace.Shop shop, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopCreate, parameters: new { shop.Id, shop.Name, shop.Slug, shop.Description, shop.OwnerUserId, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<Entities.Marketplace.Shop>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Marketplace.Shop?> UpdateAsync(Entities.Marketplace.Shop shop, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopUpdate, parameters: new { shop.Id, shop.Name, shop.Slug, shop.Description, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Marketplace.Shop>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Marketplace.Shop?> SetStatusAsync(Guid shopId, byte status, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopSetStatus, parameters: new { ShopId = shopId, Status = status, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Marketplace.Shop>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Marketplace.Shop?> SetPlatformFeeAsync(Guid shopId, decimal platformFeePercent, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopSetPlatformFee, parameters: new { ShopId = shopId, PlatformFeePercent = platformFeePercent, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Marketplace.Shop>(command);
        }, cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopSoftDelete, parameters: new { ShopId = shopId, DeletedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }
}
