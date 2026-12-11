using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Shopping;
public interface ICouponRepository
{
    /// <summary>Reads active offer candidates with their shop names and usage counts for service-side eligibility checks.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.CouponOfferCandidate>> GetOfferCandidatesAsync(CancellationToken cancellationToken = default);

    /// <summary>Lists active, non-deleted coupons.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.Coupon>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Finds an active coupon by code for validation.</summary>
    /// <param name="code">Code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Coupon?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>Finds a non-deleted coupon by identifier.</summary>
    /// <param name="couponId">Coupon Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Coupon?> GetByIdAsync(Guid couponId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one coupon row.</summary>
    /// <param name="coupon">Coupon.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(Entities.Shopping.Coupon coupon, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates coupon fields.</summary>
    /// <param name="coupon">Coupon.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(Entities.Shopping.Coupon coupon, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes a coupon.</summary>
    /// <param name="couponId">Coupon Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(Guid couponId, Guid actorUserId, CancellationToken cancellationToken = default);
}
