using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.Common.Contracts;

namespace FreshCart.IRepository.Marketplace;
public interface IShopRepository
{
    /// <summary>Returns active shops approved for the public storefront.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.Shop>> GetApprovedAsync(IUnitOfWork unitOfWork);

    /// <summary>Returns shops the specified user owns or is actively assigned to manage.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.Shop>> GetManagedByUserAsync(IUnitOfWork unitOfWork, Guid userId);

    /// <summary>Finds an active shop by identifier.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.Shop?> GetByIdAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Finds an existing shop slug for uniqueness validation.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="slug">Slug.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.Shop?> GetBySlugAsync(IUnitOfWork unitOfWork, string slug);

    /// <summary>Checks whether the user owns the shop or has an active shop membership.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> CanManageAsync(IUnitOfWork unitOfWork, Guid shopId, Guid userId);

    /// <summary>Checks whether the user owns the shop, has a manager membership, or is a platform administrator.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> CanManageMembershipsAsync(IUnitOfWork unitOfWork, Guid shopId, Guid userId);

    /// <summary>Inserts a shop and reports whether the write succeeded.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shop">Shop.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.Shop shop, Guid actorUserId);

    /// <summary>Updates shop profile fields and reports whether the write succeeded.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shop">Shop.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.Shop shop, Guid actorUserId);

    /// <summary>Changes the approval status of one active shop.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetStatusAsync(IUnitOfWork unitOfWork, Guid shopId, byte status, Guid actorUserId);

    /// <summary>Updates the platform commission rate for one active shop.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="platformFeePercent">Platform Fee Percent.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SetPlatformFeeAsync(IUnitOfWork unitOfWork, Guid shopId, decimal platformFeePercent, Guid actorUserId);

    /// <summary>Soft-deletes one shop and preserves its data.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid shopId, Guid actorUserId);

    /// <summary>Returns one page of active approved shops for storefront discovery and the total number of matches.</summary>
    /// <param name="unitOfWork">Connection and transaction of the operation.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <returns>The page; <c>TotalCount</c> is 0 when the page is past the last row.</returns>
    Task<PageResult<Entities.Marketplace.ShopPageRecord>> GetApprovedPageAsync(IUnitOfWork unitOfWork, PageArguments page);

    /// <summary>Returns one page of the shops the user owns, is assigned to manage or administers, searched by name or slug.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <param name="userId">userId.</param>
    /// <param name="status">status.</param>
    /// <returns>The page rows with the total number of matches.</returns>
    Task<PageResult<Entities.Marketplace.ManagedShopPageRecord>> GetManagedPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid userId, byte? status);
}
