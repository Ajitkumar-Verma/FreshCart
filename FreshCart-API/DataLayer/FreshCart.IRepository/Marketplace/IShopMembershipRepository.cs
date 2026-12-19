using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;

namespace FreshCart.IRepository.Marketplace;
public interface IShopMembershipRepository
{
    /// <summary>Returns a bounded list of matching active accounts not already assigned to or owning the selected shop.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="query">Query.</param>
    /// <param name="take">Take.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.ShopMemberCandidate>> SearchCandidatesAsync(IUnitOfWork unitOfWork, Guid shopId, string query, int take);

    /// <summary>Returns active memberships for one shop.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.ShopMembership>> GetByShopAsync(IUnitOfWork unitOfWork, Guid shopId);

    /// <summary>Finds a non-deleted membership by shop and membership identifiers.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="membershipId">Membership Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.ShopMembership?> GetByIdAsync(IUnitOfWork unitOfWork, Guid shopId, Guid membershipId);

    /// <summary>Checks whether a non-deleted membership exists for one user and shop.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<bool> ExistsAsync(IUnitOfWork unitOfWork, Guid shopId, Guid userId);

    /// <summary>Creates one staff membership row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="membership">Membership.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopMembership membership, Guid actorUserId);

    /// <summary>Updates a membership role and active state.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="membership">Membership.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Marketplace.ShopMembership membership, Guid actorUserId);

    /// <summary>Soft-deletes and deactivates a membership.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="membershipId">Membership Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid shopId, Guid membershipId, Guid actorUserId);

    /// <summary>Returns one page of the active memberships of a shop, searched by name, email or shop role.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <param name="shopId">shopId.</param>
    /// <returns>The page rows with the total number of matches.</returns>
    Task<PageResult<Entities.Marketplace.ShopMembershipPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId);
}
