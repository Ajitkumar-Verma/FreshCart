using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using System.Data;

namespace FreshCart.Repository.Catalog;
/// <summary>SQL Server implementation using Dapper and stored procedures only.</summary>
public sealed class ProductRepository(IUnitOfWork unitOfWork) : IProductRepository
{
    public async Task<IReadOnlyList<Entities.Catalog.Product>> GetAvailableAsync(Guid? shopId = null, Guid? categoryId = null, string? search = null, decimal? minimumPrice = null, decimal? maximumPrice = null, bool availableOnly = false, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductGetAvailable, parameters: new { ShopId = shopId, CategoryId = categoryId, Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(), MinimumPrice = minimumPrice, MaximumPrice = maximumPrice, AvailableOnly = availableOnly }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Catalog.Product>(command)).AsList();
        }, cancellationToken: cancellationToken);
    }

    public async Task<Entities.Catalog.Product?> GetByIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductGetById, parameters: new { ProductId = productId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Catalog.Product>(command);
        }, cancellationToken: cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Catalog.Product>> GetManagedByShopAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductGetManagedByShop, parameters: new { ShopId = shopId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Catalog.Product>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.Product?> GetForManagementAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductGetForManagement, parameters: new { ProductId = productId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Catalog.Product>(command);
        }, cancellationToken);
    }

    public async Task<Guid?> GetShopIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductGetShopId, parameters: new { ProductId = productId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Guid?>(command);
        }, cancellationToken);
    }

    public async Task CreateAsync(Guid productId, Guid shopId, Guid categoryId, string name, string? description, Entities.Catalog.ProductFreshnessDetails freshness, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductCreate, parameters: new { ProductId = productId, ShopId = shopId, CategoryId = categoryId, Name = name, Description = description, freshness.Origin, freshness.Season, freshness.Grade, PackedOn = freshness.PackedOn, freshness.StorageInstructions, freshness.CertificationName, freshness.CertificationReference, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task CreateVariantAsync(Entities.Catalog.ProductVariant variant, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductVariantCreate, parameters: new { variant.Id, variant.ProductId, variant.SKU, variant.UnitName, variant.UnitQuantity, variant.UnitPrice, variant.CurrencyCode, variant.IsDefault, CreatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task CreatePriceHistoryAsync(Guid priceHistoryId, Guid productVariantId, decimal? oldPrice, decimal newPrice, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductPriceHistoryCreate, parameters: new { Id = priceHistoryId, ProductVariantId = productVariantId, OldPrice = oldPrice, NewPrice = newPrice, ChangedByUserId = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task UpdateAsync(Guid productId, Guid categoryId, string name, string? description, Entities.Catalog.ProductFreshnessDetails freshness, bool isActive, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductUpdate, parameters: new { ProductId = productId, CategoryId = categoryId, Name = name, Description = description, freshness.Origin, freshness.Season, freshness.Grade, PackedOn = freshness.PackedOn, freshness.StorageInstructions, freshness.CertificationName, freshness.CertificationReference, IsActive = isActive, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<bool> SoftDeleteAsync(Guid productId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductSoftDelete, parameters: new { ProductId = productId, DeletedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Catalog.ProductVariant>> GetVariantsAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductVariantGetAll, parameters: new { ProductId = productId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Catalog.ProductVariant>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Catalog.ProductVariant>> GetVariantsForManagementAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductVariantGetForManagement, parameters: new { ProductId = productId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return (await connection.QueryAsync<Entities.Catalog.ProductVariant>(command)).AsList();
        }, cancellationToken);
    }

    public async Task<Entities.Catalog.ProductVariant?> GetVariantByIdAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductVariantGetById, parameters: new { VariantId = variantId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Entities.Catalog.ProductVariant>(command);
        }, cancellationToken);
    }

    public async Task<Guid?> GetProductIdByVariantIdAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductVariantGetProductId, parameters: new { VariantId = variantId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleOrDefaultAsync<Guid?>(command);
        }, cancellationToken);
    }

    public async Task<bool> VariantSkuExistsAsync(string sku, Guid? exceptVariantId = null, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync((connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductVariantSkuExists, parameters: new { Sku = sku, ExceptVariantId = exceptVariantId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }

    public async Task ClearDefaultVariantAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductVariantClearDefault, parameters: new { ProductId = productId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task UpdateVariantAsync(Entities.Catalog.ProductVariant variant, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductVariantUpdate, parameters: new { variant.Id, variant.ProductId, variant.SKU, variant.UnitName, variant.UnitQuantity, variant.UnitPrice, variant.CurrencyCode, variant.IsDefault, variant.IsActive, UpdatedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
            await connection.ExecuteAsync(command);
        }, cancellationToken);
    }

    public async Task<bool> SoftDeleteVariantAsync(Guid variantId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return await unitOfWork.WithConnectionAsync(async (connection, transaction) =>
        {
            var command = new CommandDefinition(commandText: StoredProcedure.CatalogProductVariantSoftDelete, parameters: new { VariantId = variantId, DeletedBy = actorUserId }, transaction: transaction, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);

            return await connection.QuerySingleAsync<bool>(command);
        }, cancellationToken);
    }
}
