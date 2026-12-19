using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Persistence;
namespace FreshCart.IRepository.Shopping;
public interface ICouponRepository
{
    /// <summary>Reads active offer candidates with their shop names and usage counts for service-side eligibility checks.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.CouponOfferCandidate>> GetOfferCandidatesAsync(IUnitOfWork unitOfWork);

    /// <summary>Lists active, non-deleted coupons.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.Coupon>> GetAllAsync(IUnitOfWork unitOfWork);

    /// <summary>Finds an active coupon by code for validation.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="code">Code.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Coupon?> GetByCodeAsync(IUnitOfWork unitOfWork, string code);

    /// <summary>Finds a non-deleted coupon by identifier.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="couponId">Coupon Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Coupon?> GetByIdAsync(IUnitOfWork unitOfWork, Guid couponId);

    /// <summary>Inserts one coupon row.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="coupon">Coupon.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateAsync(IUnitOfWork unitOfWork, Entities.Shopping.Coupon coupon, Guid actorUserId);

    /// <summary>Updates coupon fields.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="coupon">Coupon.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateAsync(IUnitOfWork unitOfWork, Entities.Shopping.Coupon coupon, Guid actorUserId);

    /// <summary>Soft-deletes a coupon.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="couponId">Coupon Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteAsync(IUnitOfWork unitOfWork, Guid couponId, Guid actorUserId);

    /// <summary>Returns one page of coupons searched by code; with a user, only coupons of shops that user manages, otherwise all coupons.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <param name="managedByUserId">managedByUserId.</param>
    /// <param name="isActive">isActive.</param>
    /// <returns>The page rows with the total number of matches.</returns>
    Task<PageResult<Entities.Shopping.CouponPageRecord>> GetPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid? managedByUserId, bool? isActive);
}
