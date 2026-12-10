using FreshCart.Common.Marketplace;

namespace FreshCart.IService.Marketplace;
public interface IShopMembershipService
{
    /// <summary>Searches active accounts by name, email or ID for authorized shop managers, excluding existing members and the owner; empty queries return no accounts.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="query">Query.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<ShopMemberCandidate>> SearchCandidatesAsync(Guid shopId, string? query, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists active staff memberships after verifying shop management access.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<ShopMembership>> GetByShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Adds a staff member to a shop under a supported membership role.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<ShopMembership> AddAsync(Guid shopId, ShopMembershipRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates the role of one shop membership.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="membershipId">Membership Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<ShopMembership> UpdateAsync(Guid shopId, Guid membershipId, ShopMembershipRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Deactivates a membership while preserving its audit history.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="membershipId">Membership Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid shopId, Guid membershipId, Guid actorUserId, CancellationToken cancellationToken = default);
}
