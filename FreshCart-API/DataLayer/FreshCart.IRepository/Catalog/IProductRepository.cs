using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;
using FreshCart.Common.Contracts;

namespace FreshCart.IRepository.Catalog;
public interface IProductRepository
{
    /// <summary>Loads filtered active catalog rows by calling the catalog listing stored procedure.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="search">Search.</param>
    /// <param name="minimumPrice">Minimum Price.</param>
    /// <param name="maximumPrice">Maximum Price.</param>
    /// <param name="availableOnly">Available Only.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Product>> GetAvailableAsync(IUnitOfWork unitOfWork, Guid? shopId = null, Guid? categoryId = null, string? search = null, decimal? minimumPrice = null, decimal? maximumPrice = null, bool availableOnly = false);

    /// <summary>Loads one active catalog row by GUID using the catalog detail stored procedure.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Product?> GetByIdAsync(IUnitOfWork unitOfWork, Guid productId);

    /// <summary>Lists all non-deleted products, including inactive products, within one shop.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.Product>> GetManagedByShopAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Returns one page of non-deleted products, including inactive ones, in every shop the actor manages, with the total number of matches.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">The checked page, query and sort values.</param>
    /// <param name="actorUserId">The signed-in account; only shops it owns, belongs to or administers are read.</param>
    /// <param name="shopId">Only products of this shop, or null for every managed shop.</param>
    /// <returns>The page; <c>TotalCount</c> is 0 when the page is past the last row.</returns>
    Task<PageResult<Entities.Catalog.Product>> GetManagedPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid actorUserId, Guid? shopId);

    /// <summary>Returns a product and default variant without storefront approval filters for owner management.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.Product?> GetForManagementAsync(IUnitOfWork unitOfWork, Guid productId);

    /// <summary>Returns the active shop that owns a product.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<Guid?> GetShopIdAsync(IUnitOfWork unitOfWork, Guid productId);

    /// <summary>Inserts the product row only.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="name">Name.</param>
    /// <param name="description">Description.</param>
    /// <param name="freshness">Freshness.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateAsync(IUnitOfWork unitOfWork, Guid productId, Guid shopId, Guid categoryId, string name, string? description, Entities.Catalog.ProductFreshnessDetails freshness, Guid actorUserId);

    /// <summary>Inserts the initial product variant only.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="variant">Variant.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreateVariantAsync(IUnitOfWork unitOfWork, Entities.Catalog.ProductVariant variant, Guid actorUserId);

    /// <summary>Inserts one initial price history row for a newly created variant.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="priceHistoryId">Price History Id.</param>
    /// <param name="productVariantId">Product Variant Id.</param>
    /// <param name="oldPrice">Old Price.</param>
    /// <param name="newPrice">New Price.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task CreatePriceHistoryAsync(IUnitOfWork unitOfWork, Guid priceHistoryId, Guid productVariantId, decimal? oldPrice, decimal newPrice, Guid actorUserId);

    /// <summary>Updates the editable product fields only.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="categoryId">Category Id.</param>
    /// <param name="name">Name.</param>
    /// <param name="description">Description.</param>
    /// <param name="freshness">Freshness.</param>
    /// <param name="isActive">Is Active.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task UpdateAsync(IUnitOfWork unitOfWork, Guid productId, Guid categoryId, string name, string? description, Entities.Catalog.ProductFreshnessDetails freshness, bool isActive, Guid actorUserId);

    /// <summary>Soft-deletes one product row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid productId, Guid actorUserId);

    /// <summary>Returns active variants for a publicly available product.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.ProductVariant>> GetVariantsAsync(IUnitOfWork unitOfWork, Guid productId);

    /// <summary>Returns non-deleted variants for management, including inactive products.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Catalog.ProductVariant>> GetVariantsForManagementAsync(IUnitOfWork unitOfWork, Guid productId);

    /// <summary>Finds one non-deleted variant by identifier.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Catalog.ProductVariant?> GetVariantByIdAsync(IUnitOfWork unitOfWork, Guid variantId);

    /// <summary>Returns the parent product identifier for a variant.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task<Guid?> GetProductIdByVariantIdAsync(IUnitOfWork unitOfWork, Guid variantId);

    /// <summary>Checks whether an SKU is already assigned to another variant.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="sku">Sku.</param>
    /// <param name="exceptVariantId">Except Variant Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> VariantSkuExistsAsync(IUnitOfWork unitOfWork, string sku, Guid? exceptVariantId = null);

    /// <summary>Clears the default flag from active variants of one product.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="productId">Product Id.</param>
    /// <returns>The operation result.</returns>
    Task ClearDefaultVariantAsync(IUnitOfWork unitOfWork, Guid productId);

    /// <summary>Updates the editable fields of one variant.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="variant">Variant.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task UpdateVariantAsync(IUnitOfWork unitOfWork, Entities.Catalog.ProductVariant variant, Guid actorUserId);

    /// <summary>Soft-deletes one non-default variant.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="variantId">Variant Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteVariantAsync(IUnitOfWork unitOfWork, Guid variantId, Guid actorUserId);
}
