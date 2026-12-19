using Entities = FreshCart.Common.Entities;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using System.Data;
using FreshCart.Common.Contracts;

namespace FreshCart.Repository.Catalog;
/// <summary>SQL Server implementation using Dapper and stored procedures only.</summary>
public class ProductRepository : IProductRepository
{
    public async Task<IReadOnlyList<Entities.Catalog.Product>> GetAvailableAsync(IUnitOfWork unitOfWork, Guid? shopId = null, Guid? categoryId = null, string? search = null, decimal? minimumPrice = null, decimal? maximumPrice = null, bool availableOnly = false)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Catalog.Product>(
            StoredProcedures.CatalogProductGetAvailable,
            new
            {
                ShopId = shopId,
                CategoryId = categoryId,
                Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(),
                MinimumPrice = minimumPrice,
                MaximumPrice = maximumPrice,
                AvailableOnly = availableOnly
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Catalog.Product?> GetByIdAsync(IUnitOfWork unitOfWork, Guid productId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Catalog.Product>(
            StoredProcedures.CatalogProductGetById,
            new
            {
                ProductId = productId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Catalog.Product>> GetManagedByShopAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Catalog.Product>(
            StoredProcedures.CatalogProductGetManagedByShop,
            new
            {
                ShopId = shopId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public Task<PageResult<Entities.Catalog.Product>> GetManagedPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid actorUserId, Guid? shopId)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Catalog.Product>(unitOfWork, StoredProcedures.CatalogProductGetManagedPage, page, new { ActorUserId = actorUserId, ShopId = shopId });
    }

    public async Task<Entities.Catalog.Product?> GetForManagementAsync(IUnitOfWork unitOfWork, Guid productId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Catalog.Product>(
            StoredProcedures.CatalogProductGetForManagement,
            new
            {
                ProductId = productId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Guid?> GetShopIdAsync(IUnitOfWork unitOfWork, Guid productId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Guid?>(
            StoredProcedures.CatalogProductGetShopId,
            new
            {
                ProductId = productId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateAsync(IUnitOfWork unitOfWork, Guid productId, Guid shopId, Guid categoryId, string name, string? description, Entities.Catalog.ProductFreshnessDetails freshness, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.CatalogProductCreate,
            new
            {
                ProductId = productId,
                ShopId = shopId,
                CategoryId = categoryId,
                Name = name,
                Description = description,
                freshness.Origin,
                freshness.Season,
                freshness.Grade,
                PackedOn = freshness.PackedOn,
                freshness.StorageInstructions,
                freshness.CertificationName,
                freshness.CertificationReference,
                CreatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreateVariantAsync(IUnitOfWork unitOfWork, Entities.Catalog.ProductVariant variant, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.CatalogProductVariantCreate,
            new
            {
                variant.Id,
                variant.ProductId,
                variant.SKU,
                variant.UnitName,
                variant.UnitQuantity,
                variant.UnitPrice,
                variant.CurrencyCode,
                variant.IsDefault,
                CreatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task CreatePriceHistoryAsync(IUnitOfWork unitOfWork, Guid priceHistoryId, Guid productVariantId, decimal? oldPrice, decimal newPrice, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.CatalogProductPriceHistoryCreate,
            new
            {
                Id = priceHistoryId,
                ProductVariantId = productVariantId,
                OldPrice = oldPrice,
                NewPrice = newPrice,
                ChangedByUserId = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateAsync(IUnitOfWork unitOfWork, Guid productId, Guid categoryId, string name, string? description, Entities.Catalog.ProductFreshnessDetails freshness, bool isActive, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.CatalogProductUpdate,
            new
            {
                ProductId = productId,
                CategoryId = categoryId,
                Name = name,
                Description = description,
                freshness.Origin,
                freshness.Season,
                freshness.Grade,
                PackedOn = freshness.PackedOn,
                freshness.StorageInstructions,
                freshness.CertificationName,
                freshness.CertificationReference,
                IsActive = isActive,
                UpdatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid productId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CatalogProductSoftDelete,
            new
            {
                ProductId = productId,
                DeletedBy = actorUserId
            }
        );
    }

    public async Task<IReadOnlyList<Entities.Catalog.ProductVariant>> GetVariantsAsync(IUnitOfWork unitOfWork, Guid productId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Catalog.ProductVariant>(
            StoredProcedures.CatalogProductVariantGetAll,
            new
            {
                ProductId = productId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<IReadOnlyList<Entities.Catalog.ProductVariant>> GetVariantsForManagementAsync(IUnitOfWork unitOfWork, Guid productId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Catalog.ProductVariant>(
            StoredProcedures.CatalogProductVariantGetForManagement,
            new
            {
                ProductId = productId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task<Entities.Catalog.ProductVariant?> GetVariantByIdAsync(IUnitOfWork unitOfWork, Guid variantId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Catalog.ProductVariant>(
            StoredProcedures.CatalogProductVariantGetById,
            new
            {
                VariantId = variantId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<Guid?> GetProductIdByVariantIdAsync(IUnitOfWork unitOfWork, Guid variantId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Guid?>(
            StoredProcedures.CatalogProductVariantGetProductId,
            new
            {
                VariantId = variantId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> VariantSkuExistsAsync(IUnitOfWork unitOfWork, string sku, Guid? exceptVariantId = null)
    {
        return await unitOfWork.Connection.QuerySingleAsync<bool>(
            StoredProcedures.CatalogProductVariantSkuExists,
            new
            {
                Sku = sku,
                ExceptVariantId = exceptVariantId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task ClearDefaultVariantAsync(IUnitOfWork unitOfWork, Guid productId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.CatalogProductVariantClearDefault,
            new
            {
                ProductId = productId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateVariantAsync(IUnitOfWork unitOfWork, Entities.Catalog.ProductVariant variant, Guid actorUserId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.CatalogProductVariantUpdate,
            new
            {
                variant.Id,
                variant.ProductId,
                variant.SKU,
                variant.UnitName,
                variant.UnitQuantity,
                variant.UnitPrice,
                variant.CurrencyCode,
                variant.IsDefault,
                variant.IsActive,
                UpdatedBy = actorUserId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> SoftDeleteVariantAsync(IUnitOfWork unitOfWork, Guid variantId, Guid actorUserId)
    {
        return await StoredProcedureExecution.ExecuteAsync(
            unitOfWork,
            StoredProcedures.CatalogProductVariantSoftDelete,
            new
            {
                VariantId = variantId,
                DeletedBy = actorUserId
            }
        );
    }
}
