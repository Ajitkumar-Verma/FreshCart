using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Contracts;

namespace FreshCart.IService.Marketplace;
/// <summary>Reads and manages shops.</summary>
public interface IShopService
{
    /// <summary>Lists active approved shops for storefront discovery.</summary>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Marketplace.Shop>> GetApprovedAsync();

    /// <summary>Lists active shops owned by or assigned to the current user.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Marketplace.Shop>> GetManagedAsync(Guid actorUserId);

    /// <summary>Returns one active shop after verifying that the caller can manage it.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.Shop> GetManagedByIdAsync(Guid shopId, Guid actorUserId);

    /// <summary>Creates a shop in pending-approval state for the current owner.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.Shop> CreateAsync(DTOs.Marketplace.ShopInput request, Guid actorUserId);

    /// <summary>Updates a shop after verifying the caller manages it.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.Shop> UpdateAsync(Guid shopId, DTOs.Marketplace.ShopInput request, Guid actorUserId);

    /// <summary>Changes shop approval status; only a platform administrator may call this operation.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.Shop> SetStatusAsync(Guid shopId, byte status, Guid actorUserId);

    /// <summary>Changes the platform commission rate for a shop; only a platform administrator may call this operation.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="platformFeePercent">Platform Fee Percent.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.Shop> SetPlatformFeeAsync(Guid shopId, decimal platformFeePercent, Guid actorUserId);

    /// <summary>Soft-deletes a shop after verifying the caller manages it.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid shopId, Guid actorUserId);

    /// <summary>Pages active approved shops for storefront discovery with server-side search and sorting.</summary>
    /// <param name="request">Page, page size, query, sort, direction.</param>
    /// <returns>One page of approved shops with the total number of matches.</returns>
    /// <exception cref="FreshCart.Common.Exceptions.ValidationAppException">The paging values, the sort key, the direction or a filter are not allowed.</exception>
    Task<PageResult<DTOs.Marketplace.Shop>> GetApprovedPageAsync(SortablePageRequest request);

    /// <summary>Pages the shops the user owns, manages or administers with search, status filter and sorting.</summary>
    /// <param name="request">The validated-by-service page request.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The page of rows with the total number of matches.</returns>
    Task<PageResult<DTOs.Marketplace.Shop>> GetManagedPageAsync(DTOs.Marketplace.ManagedShopPageInput request, Guid actorUserId);
}
