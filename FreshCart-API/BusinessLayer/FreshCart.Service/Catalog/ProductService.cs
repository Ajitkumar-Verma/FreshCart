using System.Data;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Catalog;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Catalog;
using FreshCart.Service.Common;
using FreshCart.Common.Contracts;

namespace FreshCart.Service.Catalog;
public sealed class ProductService(
    ICoreServices coreServices,
    IProductRepository products,
    ICategoryRepository categories,
    IShopRepository shops) : ServiceBase(coreServices), IProductService
{
    public async Task<IReadOnlyList<DTOs.Catalog.Product>> GetAvailableAsync(Guid? shopId = null, Guid? categoryId = null, string? search = null, decimal? minimumPrice = null, decimal? maximumPrice = null, bool availableOnly = false)
    {
        Guard.ThrowIf<ValidationAppException>(shopId == Guid.Empty, AppErrorCodes.ShopIdInvalid);
        Guard.ThrowIf<ValidationAppException>(categoryId == Guid.Empty, AppErrorCodes.CategoryIdInvalid);
        Guard.ThrowIf<ValidationAppException>(minimumPrice < 0 || maximumPrice < 0 || minimumPrice.HasValue && maximumPrice.HasValue && minimumPrice > maximumPrice, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var result = await products.GetAvailableAsync(unitOfWork, shopId, categoryId, search, minimumPrice, maximumPrice, availableOnly);

        return Mapper.Map<IReadOnlyList<DTOs.Catalog.Product>>(result);
    }

    public async Task<DTOs.Catalog.Product?> GetByIdAsync(Guid productId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await GetByIdAsync(unitOfWork, productId);
    }

    public async Task<DTOs.Catalog.Product?> GetByIdAsync(IUnitOfWork unitOfWork, Guid productId)
    {
        Guard.ThrowIf<ValidationAppException>(productId == Guid.Empty, AppErrorCodes.ProductIdInvalid);

        var result = await products.GetByIdAsync(unitOfWork, productId);

        return Mapper.Map<DTOs.Catalog.Product?>(result);
    }

    public async Task<IReadOnlyList<DTOs.Catalog.Product>> GetManagedAsync(Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var result = new List<Entities.Catalog.Product>();
        foreach (var shop in await shops.GetManagedByUserAsync(unitOfWork, actorUserId))
        {
            result.AddRange(await products.GetManagedByShopAsync(unitOfWork, shop.Id));
        }

        return Mapper.Map<IReadOnlyList<DTOs.Catalog.Product>>(result.OrderBy(product => product.Name).ThenBy(product => product.ProductId).ToArray());
    }

    public async Task<PageResult<DTOs.Catalog.Product>> GetManagedPageAsync(DTOs.Catalog.ManagedProductPageInput request, Guid actorUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.Products);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await products.GetManagedPageAsync(unitOfWork, page, actorUserId, request.ShopId);

        return rows.Map(Mapper.Map<DTOs.Catalog.Product>);
    }

    public async Task<DTOs.Catalog.Product> GetManagedByIdAsync(Guid productId, Guid actorUserId)
    {
        Guard.ThrowIf<ValidationAppException>(productId == Guid.Empty, AppErrorCodes.ProductIdInvalid);

        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureCanManageProductAsync(unitOfWork, productId, actorUserId);

        var result = Guard.Found(await products.GetForManagementAsync(unitOfWork, productId));

        return Mapper.Map<DTOs.Catalog.Product>(result);
    }

    public async Task<DTOs.Catalog.Product> CreateAsync(DTOs.Catalog.ProductCreateInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            Guard.ThrowIf<ValidationAppException>(request.ShopId == Guid.Empty, AppErrorCodes.ShopIdInvalid);
            Guard.ThrowIf<ValidationAppException>(request.CategoryId == Guid.Empty, AppErrorCodes.CategoryIdInvalid);
            Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, request.ShopId, actorUserId), AppErrorCodes.Forbidden);
            Guard.ThrowIfNot<ValidationAppException>(await categories.ExistsAsync(unitOfWork, request.CategoryId), AppErrorCodes.CategoryIdInvalid);

            var productId = unitOfWork.GeneratePrimaryKey();
            var variantId = unitOfWork.GeneratePrimaryKey();
            var priceHistoryId = unitOfWork.GeneratePrimaryKey();
            var name = request.Name.Trim();
            var sku = request.SKU.Trim().ToUpperInvariant();
            var unitName = request.UnitName.Trim();
            var currencyCode = request.CurrencyCode.Trim().ToUpperInvariant();
            var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
            var freshness = BuildProductFreshnessDetails(request);
            ValidateFreshnessDetails(freshness, Clock.GetUtcNow().UtcDateTime);

            var variant = new Entities.Catalog.ProductVariant
            {
                Id = variantId,
                ProductId = productId,
                SKU = sku,
                UnitName = unitName,
                UnitQuantity = request.UnitQuantity,
                UnitPrice = request.UnitPrice,
                CurrencyCode = currencyCode,
                IsDefault = true,
                IsActive = true
            };

            await products.CreateAsync(unitOfWork, productId, request.ShopId, request.CategoryId, name, description, freshness, actorUserId);

            await products.CreateVariantAsync(unitOfWork, variant, actorUserId);

            await products.CreatePriceHistoryAsync(unitOfWork, priceHistoryId, variantId, null, request.UnitPrice, actorUserId);

            await unitOfWork.Save();

            var created = new Entities.Catalog.Product
            {
                ProductId = productId,
                ProductVariantId = variantId,
                ShopId = request.ShopId,
                CategoryId = request.CategoryId,
                Name = name,
                Description = description,
                Origin = freshness.Origin,
                Season = freshness.Season,
                Grade = freshness.Grade,
                PackedOn = freshness.PackedOn,
                StorageInstructions = freshness.StorageInstructions,
                CertificationName = freshness.CertificationName,
                CertificationReference = freshness.CertificationReference,
                SKU = sku,
                UnitName = unitName,
                UnitQuantity = request.UnitQuantity,
                Price = request.UnitPrice,
                CurrencyCode = currencyCode,
                IsAvailable = false
            };

            return Mapper.Map<DTOs.Catalog.Product>(created);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Catalog.Product> UpdateAsync(Guid productId, DTOs.Catalog.ProductUpdateInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            Guard.ThrowIf<ValidationAppException>(productId == Guid.Empty, AppErrorCodes.ProductIdInvalid);

            await EnsureCanManageProductAsync(unitOfWork, productId, actorUserId);
            Guard.ThrowIfNot<ValidationAppException>(await categories.ExistsAsync(unitOfWork, request.CategoryId), AppErrorCodes.CategoryIdInvalid);

            var freshness = BuildProductFreshnessDetails(request);
            ValidateFreshnessDetails(freshness, Clock.GetUtcNow().UtcDateTime);

            await products.UpdateAsync(unitOfWork, productId, request.CategoryId, request.Name.Trim(), string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(), freshness, request.IsActive, actorUserId);

            var result = Guard.Found(await products.GetForManagementAsync(unitOfWork, productId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Catalog.Product>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid productId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            Guard.ThrowIf<ValidationAppException>(productId == Guid.Empty, AppErrorCodes.ProductIdInvalid);

            await EnsureCanManageProductAsync(unitOfWork, productId, actorUserId);

            Guard.ThrowIfNot<NotFoundAppException>(await products.SoftDeleteAsync(unitOfWork, productId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<DTOs.Catalog.ProductVariant>> GetVariantsAsync(Guid productId)
    {
        Guard.ThrowIf<ValidationAppException>(productId == Guid.Empty, AppErrorCodes.ProductIdInvalid);

        await using var unitOfWork = await InitialiseUnitOfWork();

        Guard.ThrowIf<NotFoundAppException>(await products.GetByIdAsync(unitOfWork, productId) is null, AppErrorCodes.NotFound);

        var result = await products.GetVariantsAsync(unitOfWork, productId);

        return Mapper.Map<IReadOnlyList<DTOs.Catalog.ProductVariant>>(result);
    }

    public async Task<DTOs.Catalog.ProductVariant> GetVariantForManagementAsync(Guid variantId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var result = await GetVariantForManagementAsync(unitOfWork, variantId, actorUserId);

        return Mapper.Map<DTOs.Catalog.ProductVariant>(result);
    }

    public async Task<DTOs.Catalog.ProductVariant> GetVariantForStoreAsync(Guid variantId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await GetVariantForStoreAsync(unitOfWork, variantId);
    }

    public async Task<DTOs.Catalog.ProductVariant> GetVariantForStoreAsync(IUnitOfWork unitOfWork, Guid variantId)
    {
        var variant = Guard.Found(await products.GetVariantByIdAsync(unitOfWork, variantId));
        Guard.ThrowIfNot<NotFoundAppException>(variant.IsActive, AppErrorCodes.NotFound);

        var productId = await products.GetProductIdByVariantIdAsync(unitOfWork, variantId);
        Guard.ThrowIf<NotFoundAppException>(productId is null, AppErrorCodes.NotFound);

        Guard.Found(await products.GetByIdAsync(unitOfWork, productId!.Value));

        return Mapper.Map<DTOs.Catalog.ProductVariant>(variant);
    }

    public async Task<DTOs.Catalog.ProductVariant> CreateVariantAsync(Guid productId, DTOs.Catalog.ProductVariantInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            Guard.ThrowIf<ValidationAppException>(request.IsDefault && !request.IsActive, AppErrorCodes.Validation);

            await EnsureCanManageProductAsync(unitOfWork, productId, actorUserId);
            Guard.ThrowIf<ConflictAppException>(await products.VariantSkuExistsAsync(unitOfWork, request.SKU.Trim().ToUpperInvariant()), AppErrorCodes.ProductVariantSkuExists);

            var variant = BuildProductVariant(request, productId, unitOfWork.GeneratePrimaryKey());
            var priceHistoryId = unitOfWork.GeneratePrimaryKey();

            if (variant.IsDefault)
            {
                await products.ClearDefaultVariantAsync(unitOfWork, productId);
            }

            await products.CreateVariantAsync(unitOfWork, variant, actorUserId);

            await products.CreatePriceHistoryAsync(unitOfWork, priceHistoryId, variant.Id, null, variant.UnitPrice, actorUserId);

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Catalog.ProductVariant>(variant);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Catalog.ProductVariant> UpdateVariantAsync(Guid variantId, DTOs.Catalog.ProductVariantInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            Guard.ThrowIf<ValidationAppException>(request.IsDefault && !request.IsActive, AppErrorCodes.Validation);

            var existing = await GetVariantForManagementAsync(unitOfWork, variantId, actorUserId);
            Guard.ThrowIf<ConflictAppException>(existing.IsDefault && !request.IsDefault, AppErrorCodes.DefaultVariantRequired);
            Guard.ThrowIf<ConflictAppException>(await products.VariantSkuExistsAsync(unitOfWork, request.SKU.Trim().ToUpperInvariant(), variantId), AppErrorCodes.ProductVariantSkuExists);

            var updated = BuildProductVariant(request, existing.ProductId, variantId);
            updated.IsActive = request.IsActive;
            var priceHistoryId = unitOfWork.GeneratePrimaryKey();

            if (updated.IsDefault && !existing.IsDefault)
            {
                await products.ClearDefaultVariantAsync(unitOfWork, existing.ProductId);
            }

            await products.UpdateVariantAsync(unitOfWork, updated, actorUserId);

            if (existing.UnitPrice != updated.UnitPrice)
            {
                await products.CreatePriceHistoryAsync(unitOfWork, priceHistoryId, variantId, existing.UnitPrice, updated.UnitPrice, actorUserId);
            }

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Catalog.ProductVariant>(updated);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteVariantAsync(Guid variantId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            var variant = await GetVariantForManagementAsync(unitOfWork, variantId, actorUserId);
            Guard.ThrowIf<ConflictAppException>(variant.IsDefault, AppErrorCodes.DefaultVariantCannotDelete);

            Guard.ThrowIfNot<NotFoundAppException>(await products.SoftDeleteVariantAsync(unitOfWork, variantId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Requires that the product exists and the actor can manage its shop.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="productId">The product being accessed.</param>
    /// <param name="actorUserId">The acting user.</param>
    private async Task EnsureCanManageProductAsync(IUnitOfWork unitOfWork, Guid productId, Guid actorUserId)
    {
        var shopId = await products.GetShopIdAsync(unitOfWork, productId);
        Guard.ThrowIf<NotFoundAppException>(shopId is null, AppErrorCodes.NotFound);

        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, shopId!.Value, actorUserId), AppErrorCodes.Forbidden);
    }

    /// <summary>Loads a variant and requires that the actor can manage its shop.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="variantId">The variant to load.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The variant.</returns>
    private async Task<Entities.Catalog.ProductVariant> GetVariantForManagementAsync(IUnitOfWork unitOfWork, Guid variantId, Guid actorUserId)
    {
        var variant = Guard.Found(await products.GetVariantByIdAsync(unitOfWork, variantId));

        var productId = await products.GetProductIdByVariantIdAsync(unitOfWork, variantId);
        Guard.ThrowIf<NotFoundAppException>(productId is null, AppErrorCodes.NotFound);

        await EnsureCanManageProductAsync(unitOfWork, productId!.Value, actorUserId);

        return variant;
    }

    /// <summary>Maps a create request to freshness details.</summary>
    /// <param name="request">The create request.</param>
    /// <returns>The freshness details.</returns>
    private Entities.Catalog.ProductFreshnessDetails BuildProductFreshnessDetails(DTOs.Catalog.ProductCreateInput request)
    {
        return Mapper.Map<DTOs.Catalog.ProductCreateInput, Entities.Catalog.ProductFreshnessDetails>(request);
    }

    /// <summary>Maps an update request to freshness details.</summary>
    /// <param name="request">The update request.</param>
    /// <returns>The freshness details.</returns>
    private Entities.Catalog.ProductFreshnessDetails BuildProductFreshnessDetails(DTOs.Catalog.ProductUpdateInput request)
    {
        return Mapper.Map<DTOs.Catalog.ProductUpdateInput, Entities.Catalog.ProductFreshnessDetails>(request);
    }

    /// <summary>Checks the freshness details rules.</summary>
    /// <param name="details">The freshness details.</param>
    /// <param name="now">The current UTC time of the operation.</param>
    private static void ValidateFreshnessDetails(Entities.Catalog.ProductFreshnessDetails details, DateTime now)
    {
        Guard.ThrowIf<ValidationAppException>(details.PackedOn > now.Date || details.CertificationReference is not null && details.CertificationName is null, AppErrorCodes.Validation);
    }

    /// <summary>Maps a variant request to an entity.</summary>
    /// <param name="request">The variant request.</param>
    /// <param name="productId">The owning product.</param>
    /// <param name="id">The variant identifier.</param>
    /// <returns>The variant entity.</returns>
    private Entities.Catalog.ProductVariant BuildProductVariant(DTOs.Catalog.ProductVariantInput request, Guid productId, Guid id)
    {
        var entity = Mapper.Map<DTOs.Catalog.ProductVariantInput, Entities.Catalog.ProductVariant>(request);
        entity.Id = id;
        entity.ProductId = productId;

        return entity;
    }
}
