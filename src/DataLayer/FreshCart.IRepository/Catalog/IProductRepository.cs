using Entities = FreshCart.Common.Entities;

namespace FreshCart.IRepository.Catalog;
public interface IProductRepository
{
    /// <summary>Loads filtered active catalog rows by calling the catalog listing stored procedure.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="search">Search.</param>
    /// <param name="minimumPrice">Minimum Price.</param>
    /// <param name="maximumPrice">Maximum Price.</param>
    /// <param name="availableOnly">Available Only.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Product>> GetAvailableAsync(Guid? shopId = null, Guid? categoryId = null, string? search = null, decimal? minimumPrice = null, decimal? maximumPrice = null, bool availableOnly = false, CancellationToken cancellationToken = default);

    /// <summary>Loads one active catalog row by GUID using the catalog detail stored procedure.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Product?> GetByIdAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Lists all non-deleted products, including inactive products, within one shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Product>> GetManagedByShopAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Returns a product and default variant without storefront approval filters for owner management.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Product?> GetForManagementAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Returns the active shop that owns a product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Guid?> GetShopIdAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Inserts the product row only.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="name">Name.</param>
    /// <param name="description">Description.</param>
    /// <param name="freshness">Freshness.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(Guid productId, Guid shopId, Guid categoryId, string name, string? description, Entities.Catalog.ProductFreshnessDetails freshness, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Inserts the initial product variant only.</summary>
    /// <param name="variant">Variant.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreateVariantAsync(Entities.Catalog.ProductVariant variant, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one initial price history row for a newly created variant.</summary>
    /// <param name="priceHistoryId">Price History Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="oldPrice">Old Price.</param>
    /// <param name="newPrice">New Price.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CreatePriceHistoryAsync(Guid priceHistoryId, Guid productVariantId, decimal? oldPrice, decimal newPrice, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates the editable product fields only.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="name">Name.</param>
    /// <param name="description">Description.</param>
    /// <param name="freshness">Freshness.</param>
    /// <param name="isActive">Is Active.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateAsync(Guid productId, Guid categoryId, string name, string? description, Entities.Catalog.ProductFreshnessDetails freshness, bool isActive, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one product row.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(Guid productId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns active variants for a publicly available product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.ProductVariant>> GetVariantsAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Returns non-deleted variants for management, including inactive products.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.ProductVariant>> GetVariantsForManagementAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Finds one non-deleted variant by identifier.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.ProductVariant?> GetVariantByIdAsync(Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>Returns the parent product identifier for a variant.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Guid?> GetProductIdByVariantIdAsync(Guid variantId, CancellationToken cancellationToken = default);

    /// <summary>Checks whether an SKU is already assigned to another variant.</summary>
    /// <param name="sku">Sku.</param>
    /// <param name="exceptVariantId">Except Variant Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> VariantSkuExistsAsync(string sku, Guid? exceptVariantId = null, CancellationToken cancellationToken = default);

    /// <summary>Clears the default flag from active variants of one product.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task ClearDefaultVariantAsync(Guid productId, CancellationToken cancellationToken = default);

    /// <summary>Updates the editable fields of one variant.</summary>
    /// <param name="variant">Variant.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task UpdateVariantAsync(Entities.Catalog.ProductVariant variant, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one non-default variant.</summary>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteVariantAsync(Guid variantId, Guid actorUserId, CancellationToken cancellationToken = default);
}
