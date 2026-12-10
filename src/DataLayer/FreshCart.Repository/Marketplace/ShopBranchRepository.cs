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
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopBranchGetPublic, parameters: new { ShopId = shopId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Marketplace.ShopBranch>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Marketplace.ShopBranch?> GetByIdAsync(Guid shopId, Guid branchId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopBranchGetById, parameters: new { ShopId = shopId, BranchId = branchId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Marketplace.ShopBranch>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Marketplace.ShopBranch> CreateAsync(Entities.Marketplace.ShopBranch branch, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopBranchCreate, parameters: new { branch.Id, branch.ShopId, branch.Name, branch.AddressLine, branch.City, branch.PostalCode, branch.Latitude, branch.Longitude, branch.IsActive, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<Entities.Marketplace.ShopBranch>(command);
        }, cancellationToken);
    }

    public async Task<Entities.Marketplace.ShopBranch?> UpdateAsync(Entities.Marketplace.ShopBranch branch, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopBranchUpdate, parameters: new { branch.Id, branch.ShopId, branch.Name, branch.AddressLine, branch.City, branch.PostalCode, branch.Latitude, branch.Longitude, branch.IsActive, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Marketplace.ShopBranch>(command);
        }, cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.MarketplaceShopBranchSoftDelete, parameters: new { ShopId = shopId, BranchId = branchId, DeletedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }
}
