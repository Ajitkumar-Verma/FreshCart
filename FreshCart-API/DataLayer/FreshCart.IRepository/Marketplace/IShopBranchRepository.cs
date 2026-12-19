using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;

namespace FreshCart.IRepository.Marketplace;
public interface IShopBranchRepository
{
    /// <summary>Returns active branches of publicly approved shops.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.ShopBranch>> GetPublicAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Finds a non-deleted branch by shop and branch identifiers.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.ShopBranch?> GetByIdAsync(IUnitOfWork unitOfWork, Guid shopId, Guid branchId);

    /// <summary>Inserts one shop branch row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="branch">Branch.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopBranch branch, Guid actorUserId);

    /// <summary>Updates branch details and reports whether the write succeeded.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="branch">Branch.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopBranch branch, Guid actorUserId);

    /// <summary>Soft-deletes one branch.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid shopId, Guid branchId, Guid actorUserId);

    /// <summary>Returns one page of the shop's branches, active or not, searched by name, city, address or postal code.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <param name="shopId">shopId.</param>
    /// <param name="isActive">isActive.</param>
    /// <returns>The page rows with the total number of matches.</returns>
    Task<PageResult<Entities.Marketplace.ShopBranchPageRecord>> GetManagedPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId, bool? isActive);
}
