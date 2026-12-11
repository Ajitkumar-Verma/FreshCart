using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Marketplace;

namespace FreshCart.IRepository.Marketplace;
public interface IShopBranchRepository
{
    /// <summary>Returns active branches of publicly approved shops.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.ShopBranch>> GetPublicAsync(Guid shopId, CancellationToken cancellationToken = default);

    /// <summary>Finds a non-deleted branch by shop and branch identifiers.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.ShopBranch?> GetByIdAsync(Guid shopId, Guid branchId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one shop branch row.</summary>
    /// <param name="branch">Branch.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(Entities.Marketplace.ShopBranch branch, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates branch details and reports whether the write succeeded.</summary>
    /// <param name="branch">Branch.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(Entities.Marketplace.ShopBranch branch, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one branch.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default);
}
