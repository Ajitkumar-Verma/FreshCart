using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Catalog;
using System.Data;

namespace FreshCart.Service.Catalog;
public sealed class ProductService(IProductRepository products, ICategoryRepository categories, IShopRepository shops, IUnitOfWork unitOfWork) : IProductService
{
    public Task<IReadOnlyList<Entities.Catalog.Product>> GetAvailableAsync(Guid? shopId = null, Guid? categoryId = null, string? search = null, decimal? minimumPrice = null, decimal? maximumPrice = null, bool availableOnly = false, CancellationToken cancellationToken = default)
    {
        if (shopId == Guid.Empty)
            throw new ValidationAppException(AppErrorCodes.ShopIdInvalid);
        if (categoryId == Guid.Empty)
            throw new ValidationAppException(AppErrorCodes.CategoryIdInvalid);
        if (minimumPrice < 0 || maximumPrice < 0 || minimumPrice.HasValue && maximumPrice.HasValue && minimumPrice > maximumPrice)
            throw new ValidationAppException();

        return products.GetAvailableAsync(shopId, categoryId, search, minimumPrice, maximumPrice, availableOnly, cancellationToken);
    }

    public Task<Entities.Catalog.Product?> GetByIdAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        if (productId == Guid.Empty)
            throw new ValidationAppException(AppErrorCodes.ProductIdInvalid);

        return products.GetByIdAsync(productId, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Catalog.Product>> GetManagedAsync(Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var result = new List<Entities.Catalog.Product>();
        foreach (var shop in await shops.GetManagedByUserAsync(actorUserId, cancellationToken))
            result.AddRange(await products.GetManagedByShopAsync(shop.Id, cancellationToken));

        return result.OrderBy(product => product.Name).ThenBy(product => product.ProductId).ToArray();
    }

    public async Task<Entities.Catalog.Product> GetManagedByIdAsync(Guid productId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (productId == Guid.Empty)
            throw new ValidationAppException(AppErrorCodes.ProductIdInvalid);
        var shopId = await products.GetShopIdAsync(productId, cancellationToken) ?? throw new NotFoundAppException();
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();

        return await products.GetForManagementAsync(productId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task<Entities.Catalog.Product> CreateAsync(DTOs.Catalog.ProductCreateInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (request.ShopId == Guid.Empty)
            throw new ValidationAppException(AppErrorCodes.ShopIdInvalid);
        if (request.CategoryId == Guid.Empty)
            throw new ValidationAppException(AppErrorCodes.CategoryIdInvalid);
        if (!await shops.CanManageAsync(request.ShopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
        if (!await categories.ExistsAsync(request.CategoryId, cancellationToken))
            throw new ValidationAppException(AppErrorCodes.CategoryIdInvalid);
        var productId = unitOfWork.CreatePrimaryKey();
        var variantId = unitOfWork.CreatePrimaryKey();
        var priceHistoryId = unitOfWork.CreatePrimaryKey();
        var name = request.Name.Trim();
        var sku = request.SKU.Trim().ToUpperInvariant();
        var unitName = request.UnitName.Trim();
        var currencyCode = request.CurrencyCode.Trim().ToUpperInvariant();
        var description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        var freshness = ToFreshnessDetails(request);
        ValidateFreshnessDetails(freshness);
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
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            await products.CreateAsync(productId, request.ShopId, request.CategoryId, name, description, freshness, actorUserId, cancellationToken);

            await products.CreateVariantAsync(variant, actorUserId, cancellationToken);

            await products.CreatePriceHistoryAsync(priceHistoryId, variantId, null, request.UnitPrice, actorUserId, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }

        return new Entities.Catalog.Product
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
    }

    public async Task<Entities.Catalog.Product> UpdateAsync(Guid productId, DTOs.Catalog.ProductUpdateInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (productId == Guid.Empty)
            throw new ValidationAppException(AppErrorCodes.ProductIdInvalid);
        var shopId = await products.GetShopIdAsync(productId, cancellationToken) ?? throw new NotFoundAppException();
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
        if (!await categories.ExistsAsync(request.CategoryId, cancellationToken))
            throw new ValidationAppException(AppErrorCodes.CategoryIdInvalid);
        var freshness = ToFreshnessDetails(request);
        ValidateFreshnessDetails(freshness);
        await products.UpdateAsync(productId, request.CategoryId, request.Name.Trim(), string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(), freshness, request.IsActive, actorUserId, cancellationToken);

        return await products.GetForManagementAsync(productId, cancellationToken) ?? throw new NotFoundAppException();
    }

    private static Entities.Catalog.ProductFreshnessDetails ToFreshnessDetails(DTOs.Catalog.ProductCreateInput request)
    {
        return new()
        {
            Origin = NormalizeOptional(request.Origin),
            Season = NormalizeOptional(request.Season),
            Grade = NormalizeOptional(request.Grade),
            PackedOn = request.PackedOn?.Date,
            StorageInstructions = NormalizeOptional(request.StorageInstructions),
            CertificationName = NormalizeOptional(request.CertificationName),
            CertificationReference = NormalizeOptional(request.CertificationReference)
        };
    }

    private static Entities.Catalog.ProductFreshnessDetails ToFreshnessDetails(DTOs.Catalog.ProductUpdateInput request)
    {
        return new()
        {
            Origin = NormalizeOptional(request.Origin),
            Season = NormalizeOptional(request.Season),
            Grade = NormalizeOptional(request.Grade),
            PackedOn = request.PackedOn?.Date,
            StorageInstructions = NormalizeOptional(request.StorageInstructions),
            CertificationName = NormalizeOptional(request.CertificationName),
            CertificationReference = NormalizeOptional(request.CertificationReference)
        };
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    private static void ValidateFreshnessDetails(Entities.Catalog.ProductFreshnessDetails details)
    {
        if (details.PackedOn > DateTime.UtcNow.Date || details.CertificationReference is not null && details.CertificationName is null)
            throw new ValidationAppException();
    }

    public async Task DeleteAsync(Guid productId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (productId == Guid.Empty)
            throw new ValidationAppException(AppErrorCodes.ProductIdInvalid);
        var shopId = await products.GetShopIdAsync(productId, cancellationToken) ?? throw new NotFoundAppException();
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
        if (!await products.SoftDeleteAsync(productId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    public async Task<IReadOnlyList<Entities.Catalog.ProductVariant>> GetVariantsAsync(Guid productId, CancellationToken cancellationToken = default)
    {
        if (productId == Guid.Empty)
            throw new ValidationAppException(AppErrorCodes.ProductIdInvalid);
        if (await products.GetByIdAsync(productId, cancellationToken)is null)
            throw new NotFoundAppException();

        return await products.GetVariantsAsync(productId, cancellationToken);
    }

    public async Task<Entities.Catalog.ProductVariant> GetVariantForManagementAsync(Guid variantId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var variant = await products.GetVariantByIdAsync(variantId, cancellationToken) ?? throw new NotFoundAppException();

        var productId = await products.GetProductIdByVariantIdAsync(variantId, cancellationToken) ?? throw new NotFoundAppException();

        var shopId = await products.GetShopIdAsync(productId, cancellationToken) ?? throw new NotFoundAppException();
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();

        return variant;
    }

    public async Task<Entities.Catalog.ProductVariant> GetVariantForStoreAsync(Guid variantId, CancellationToken cancellationToken = default)
    {
        var variant = await products.GetVariantByIdAsync(variantId, cancellationToken) ?? throw new NotFoundAppException();
        if (!variant.IsActive)
            throw new NotFoundAppException();
        var productId = await products.GetProductIdByVariantIdAsync(variantId, cancellationToken) ?? throw new NotFoundAppException();

        _ = await products.GetByIdAsync(productId, cancellationToken) ?? throw new NotFoundAppException();

        return variant;
    }

    public async Task<Entities.Catalog.ProductVariant> CreateVariantAsync(Guid productId, DTOs.Catalog.ProductVariantInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (request.IsDefault && !request.IsActive)
            throw new ValidationAppException();
        var shopId = await products.GetShopIdAsync(productId, cancellationToken) ?? throw new NotFoundAppException();
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
        if (await products.VariantSkuExistsAsync(request.SKU.Trim().ToUpperInvariant(), cancellationToken: cancellationToken))
            throw new ConflictAppException(AppErrorCodes.ProductVariantSkuExists);
        var variant = MapVariant(request, productId, unitOfWork.CreatePrimaryKey());
        var priceHistoryId = unitOfWork.CreatePrimaryKey();
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (variant.IsDefault)
                await products.ClearDefaultVariantAsync(productId, cancellationToken);
            await products.CreateVariantAsync(variant, actorUserId, cancellationToken);

            await products.CreatePriceHistoryAsync(priceHistoryId, variant.Id, null, variant.UnitPrice, actorUserId, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return variant;
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<Entities.Catalog.ProductVariant> UpdateVariantAsync(Guid variantId, DTOs.Catalog.ProductVariantInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (request.IsDefault && !request.IsActive)
            throw new ValidationAppException();
        var existing = await GetVariantForManagementAsync(variantId, actorUserId, cancellationToken);
        if (existing.IsDefault && !request.IsDefault)
            throw new ConflictAppException(AppErrorCodes.DefaultVariantRequired);
        if (await products.VariantSkuExistsAsync(request.SKU.Trim().ToUpperInvariant(), variantId, cancellationToken))
            throw new ConflictAppException(AppErrorCodes.ProductVariantSkuExists);
        var updated = MapVariant(request, existing.ProductId, variantId);
        updated.IsActive = request.IsActive;
        var priceHistoryId = unitOfWork.CreatePrimaryKey();
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (updated.IsDefault && !existing.IsDefault)
                await products.ClearDefaultVariantAsync(existing.ProductId, cancellationToken);
            await products.UpdateVariantAsync(updated, actorUserId, cancellationToken);
            if (existing.UnitPrice != updated.UnitPrice)
                await products.CreatePriceHistoryAsync(priceHistoryId, variantId, existing.UnitPrice, updated.UnitPrice, actorUserId, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);

            return updated;
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task DeleteVariantAsync(Guid variantId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var variant = await GetVariantForManagementAsync(variantId, actorUserId, cancellationToken);
        if (variant.IsDefault)
            throw new ConflictAppException(AppErrorCodes.DefaultVariantCannotDelete);
        if (!await products.SoftDeleteVariantAsync(variantId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    private static Entities.Catalog.ProductVariant MapVariant(DTOs.Catalog.ProductVariantInput request, Guid productId, Guid id)
    {
        return new()
        {
            Id = id,
            ProductId = productId,
            SKU = request.SKU.Trim().ToUpperInvariant(),
            UnitName = request.UnitName.Trim(),
            UnitQuantity = request.UnitQuantity,
            UnitPrice = request.UnitPrice,
            CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant(),
            IsDefault = request.IsDefault,
            IsActive = request.IsActive
        };
    }
}
