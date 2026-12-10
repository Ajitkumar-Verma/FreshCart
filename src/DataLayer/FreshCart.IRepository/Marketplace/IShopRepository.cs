using FreshCart.Common.Marketplace;

namespace FreshCart.IRepository.Marketplace;
public interface IShopRepository
{
    /// <summary>Returns active shops approved for the public storefront.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Shop>> GetApprovedAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns shops the specified user owns or is actively assigned to manage.</summary>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Shop>> GetManagedByUserAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Finds an active shop by identifier.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Shop?> GetByIdAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Finds an existing shop slug for uniqueness validation.</summary>
    /// <param name="slug">Slug.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Shop?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);

    /// <summary>Checks whether the user owns the shop or has an active shop membership.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> CanManageAsync(Guid shopId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Checks whether the user owns the shop, has a manager membership, or is a platform administrator.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="userId">User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> CanManageMembershipsAsync(Guid shopId, Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Inserts a shop and returns the persisted shop row.</summary>
    /// <param name="shop">Shop.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Shop> CreateAsync(Shop shop, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates shop profile fields and returns the updated shop.</summary>
    /// <param name="shop">Shop.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Shop?> UpdateAsync(Shop shop, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Changes the approval status of one active shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="status">Status.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Shop?> SetStatusAsync(Guid shopId, byte status, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates the platform commission rate for one active shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="platformFeePercent">Platform Fee Percent.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Shop?> SetPlatformFeeAsync(Guid shopId, decimal platformFeePercent, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one shop and preserves its data.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> SoftDeleteAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default);
}
