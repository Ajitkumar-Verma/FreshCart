using FreshCart.Common.Contracts;
using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Marketplace;

namespace FreshCart.IService.Marketplace;
/// <summary>Reads and manages shop memberships.</summary>
public interface IShopMembershipService
{
    /// <summary>Searches active accounts by name, email or ID for authorized shop managers, excluding existing members and the owner; empty queries return no accounts.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="query">Query.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Marketplace.ShopMemberCandidate>> SearchCandidatesAsync(Guid shopId, string? query, Guid actorUserId);

    /// <summary>Lists active staff memberships after verifying shop management access.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Marketplace.ShopMembership>> GetByShopAsync(Guid shopId, Guid actorUserId);

    /// <summary>Adds a staff member to a shop under a supported membership role.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.ShopMembership> AddAsync(Guid shopId, DTOs.Marketplace.ShopMembershipInput request, Guid actorUserId);

    /// <summary>Updates the role of one shop membership.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="membershipId">Membership Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.ShopMembership> UpdateAsync(Guid shopId, Guid membershipId, DTOs.Marketplace.ShopMembershipInput request, Guid actorUserId);

    /// <summary>Deactivates a membership while preserving its audit history.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="membershipId">Membership Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid shopId, Guid membershipId, Guid actorUserId);

    /// <summary>Pages the active memberships of a shop for a user who manages it, with search and sorting.</summary>
    /// <param name="shopId">shopId.</param>
    /// <param name="request">The validated-by-service page request.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The page of rows with the total number of matches.</returns>
    Task<PageResult<DTOs.Marketplace.ShopMembership>> GetPageAsync(Guid shopId, SortablePageRequest request, Guid actorUserId);
}
