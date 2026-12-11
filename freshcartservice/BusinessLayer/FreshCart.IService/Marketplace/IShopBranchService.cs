using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Marketplace;

namespace FreshCart.IService.Marketplace;
public interface IShopBranchService
{
    /// <summary>Lists active branches of an approved shop for storefront delivery selection.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.ShopBranch>> GetPublicAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Returns one branch after verifying the caller manages its shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.ShopBranch> GetByIdAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates a branch for a shop managed by the caller.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.ShopBranch> CreateAsync(Guid shopId, DTOs.Marketplace.ShopBranchInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates a branch after verifying shop ownership.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.ShopBranch> UpdateAsync(Guid shopId, Guid branchId, DTOs.Marketplace.ShopBranchInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes a branch while retaining its inventory and order history.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default);
}
