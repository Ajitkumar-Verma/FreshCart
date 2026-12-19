using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Marketplace;

namespace FreshCart.IService.Marketplace;
/// <summary>Reads and manages shop branches.</summary>
public interface IShopBranchService
{
    /// <summary>Lists active branches of an approved shop for storefront delivery selection.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Marketplace.ShopBranch>> GetPublicAsync(Guid shopId);

    /// <summary>Returns one branch after verifying the caller manages its shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.ShopBranch> GetByIdAsync(Guid shopId, Guid branchId, Guid actorUserId);

    /// <summary>Creates a branch for a shop managed by the caller.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.ShopBranch> CreateAsync(Guid shopId, DTOs.Marketplace.ShopBranchInput request, Guid actorUserId);

    /// <summary>Updates a branch after verifying shop ownership.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.ShopBranch> UpdateAsync(Guid shopId, Guid branchId, DTOs.Marketplace.ShopBranchInput request, Guid actorUserId);

    /// <summary>Soft-deletes a branch while retaining its inventory and order history.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid shopId, Guid branchId, Guid actorUserId);
}
