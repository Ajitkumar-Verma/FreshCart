using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Marketplace;

namespace FreshCart.IRepository.Marketplace;
public interface IShopMembershipRepository
{
    /// <summary>Returns a bounded list of matching active accounts not already assigned to or owning the selected shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="query">Query.</param>
    /// <param name="take">Take.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.ShopMemberCandidate>> SearchCandidatesAsync(Guid shopId, string query, int take, CancellationToken cancellationToken = default);

    /// <summary>Returns active memberships for one shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.ShopMembership>> GetByShopAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Finds a non-deleted membership by shop and membership identifiers.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="membershipId">Membership Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.ShopMembership?> GetByIdAsync(Guid shopId, Guid membershipId, CancellationToken cancellationToken = default);

    /// <summary>Checks whether a non-deleted membership exists for one user and shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> ExistsAsync(Guid shopId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Creates one staff membership row.</summary>
    /// <param name="membership">Membership.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(Entities.Marketplace.ShopMembership membership, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates a membership role and active state.</summary>
    /// <param name="membership">Membership.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(Entities.Marketplace.ShopMembership membership, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes and deactivates a membership.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="membershipId">Membership Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(Guid shopId, Guid membershipId, Guid actorUserId, CancellationToken cancellationToken = default);
}
