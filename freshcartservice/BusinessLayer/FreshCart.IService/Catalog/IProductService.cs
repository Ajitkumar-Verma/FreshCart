using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Catalog;
public interface IProductService
{
    /// <summary>Returns active products matching optional shop, category, text, price, and stock filters.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="search">Search.</param>
    /// <param name="minimumPrice">Minimum Price.</param>
    /// <param name="maximumPrice">Maximum Price.</param>
    /// <param name="availableOnly">Available Only.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Product>> GetAvailableAsync(Guid? shopId = null, Guid? categoryId = null, string? search = null, decimal? minimumPrice = null, decimal? maximumPrice = null, bool availableOnly = false, CancellationToken cancellationToken = default);

    /// <summary>Returns one active product by its public GUID, or null when it does not exist.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Product?> GetByIdAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Lists non-deleted products only from shops the actor is authorized to manage.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Product>> GetManagedAsync(Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns one product from its manager-facing view after verifying shop ownership.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Product> GetManagedByIdAsync(Guid productId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates a product with its initial sellable variant after verifying shop and category access.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Product> CreateAsync(DTOs.Catalog.ProductCreateInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates product details after verifying the caller manages its shop.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Product> UpdateAsync(Guid productId, DTOs.Catalog.ProductUpdateInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes a product and preserves historical order references.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid productId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns active sale variants for an approved storefront product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.ProductVariant>> GetVariantsAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Returns a product variant by identifier for its manager.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.ProductVariant> GetVariantForManagementAsync(Guid variantId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns a variant only when its product is currently visible in the public catalog.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.ProductVariant> GetVariantForStoreAsync(Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>Adds a sellable variant and records its initial price.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.ProductVariant> CreateVariantAsync(Guid productId, DTOs.Catalog.ProductVariantInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates a variant and records a price-history row when its price changes.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.ProductVariant> UpdateVariantAsync(Guid variantId, DTOs.Catalog.ProductVariantInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes a non-default variant while preserving order history.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteVariantAsync(Guid variantId, Guid actorUserId, CancellationToken cancellationToken = default);
}
