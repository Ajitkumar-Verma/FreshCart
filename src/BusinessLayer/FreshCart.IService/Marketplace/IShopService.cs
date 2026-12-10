using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Marketplace;

namespace FreshCart.IService.Marketplace;
public interface IShopService
{
    /// <summary>Lists active approved shops for storefront discovery.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.Shop>> GetApprovedAsync(CancellationToken cancellationToken = default);

    /// <summary>Lists active shops owned by or assigned to the current user.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.Shop>> GetManagedAsync(Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns one active shop after verifying that the caller can manage it.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.Shop> GetManagedByIdAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates a shop in pending-approval state for the current owner.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.Shop> CreateAsync(DTOs.Marketplace.ShopInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates a shop after verifying the caller manages it.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.Shop> UpdateAsync(Guid shopId, DTOs.Marketplace.ShopInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Changes shop approval status; only a platform administrator may call this operation.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.Shop> SetStatusAsync(Guid shopId, byte status, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Changes the platform commission rate for a shop; only a platform administrator may call this operation.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="platformFeePercent">Platform Fee Percent.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.Shop> SetPlatformFeeAsync(Guid shopId, decimal platformFeePercent, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes a shop after verifying the caller manages it.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);
}
