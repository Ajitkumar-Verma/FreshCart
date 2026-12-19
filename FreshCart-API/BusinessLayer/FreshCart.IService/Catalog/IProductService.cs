using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Persistence;
using FreshCart.Common.Contracts;

namespace FreshCart.IService.Catalog;
/// <summary>Reads and manages products and their variants.</summary>
public interface IProductService
{
    /// <summary>Returns active products matching optional shop, category, text, price, and stock filters.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="search">Search.</param>
    /// <param name="minimumPrice">Minimum Price.</param>
    /// <param name="maximumPrice">Maximum Price.</param>
    /// <param name="availableOnly">Available Only.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Catalog.Product>> GetAvailableAsync(Guid? shopId = null, Guid? categoryId = null, string? search = null, decimal? minimumPrice = null, decimal? maximumPrice = null, bool availableOnly = false);

    /// <summary>Returns one active product by its public GUID, or null when it does not exist.</summary>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.Product?> GetByIdAsync(Guid productId);

    /// <summary>Returns one active product by its public GUID inside the caller's open unit of work, or null when it does not exist.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.Product?> GetByIdAsync(IUnitOfWork unitOfWork, Guid productId);

    /// <summary>Lists non-deleted products only from shops the actor is authorized to manage.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Catalog.Product>> GetManagedAsync(Guid actorUserId);

    /// <summary>Returns one page of non-deleted products, including inactive ones, from the shops the actor may manage, searched and sorted by an allowed key.</summary>
    /// <param name="request">Page, page size, query, sort, direction and the optional shop filter.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The page with the total number of matching products.</returns>
    /// <exception cref="FreshCart.Common.Exceptions.ValidationAppException">The paging values, the sort key or the direction are not allowed.</exception>
    Task<PageResult<DTOs.Catalog.Product>> GetManagedPageAsync(DTOs.Catalog.ManagedProductPageInput request, Guid actorUserId);

    /// <summary>Returns one product from its manager-facing view after verifying shop ownership.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.Product> GetManagedByIdAsync(Guid productId, Guid actorUserId);

    /// <summary>Creates a product with its initial sellable variant after verifying shop and category access.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.Product> CreateAsync(DTOs.Catalog.ProductCreateInput request, Guid actorUserId);

    /// <summary>Updates product details after verifying the caller manages its shop.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.Product> UpdateAsync(Guid productId, DTOs.Catalog.ProductUpdateInput request, Guid actorUserId);

    /// <summary>Soft-deletes a product and preserves historical order references.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid productId, Guid actorUserId);

    /// <summary>Returns active sale variants for an approved storefront product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Catalog.ProductVariant>> GetVariantsAsync(Guid productId);

    /// <summary>Returns a product variant by identifier for its manager.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.ProductVariant> GetVariantForManagementAsync(Guid variantId, Guid actorUserId);

    /// <summary>Returns a variant only when its product is currently visible in the public catalog.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.ProductVariant> GetVariantForStoreAsync(Guid variantId);

    /// <summary>Returns a variant only when its product is currently visible in the public catalog, inside the caller's open unit of work.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.ProductVariant> GetVariantForStoreAsync(IUnitOfWork unitOfWork, Guid variantId);

    /// <summary>Adds a sellable variant and records its initial price.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.ProductVariant> CreateVariantAsync(Guid productId, DTOs.Catalog.ProductVariantInput request, Guid actorUserId);

    /// <summary>Updates a variant and records a price-history row when its price changes.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Catalog.ProductVariant> UpdateVariantAsync(Guid variantId, DTOs.Catalog.ProductVariantInput request, Guid actorUserId);

    /// <summary>Soft-deletes a non-default variant while preserving order history.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteVariantAsync(Guid variantId, Guid actorUserId);
}
