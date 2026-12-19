using FreshCart.Common.Contracts;
using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Persistence;

namespace FreshCart.IService.Shopping;
/// <summary>Manages coupons and calculates coupon offers and validation.</summary>
public interface ICouponService
{
    /// <summary>Returns eligible offers for one directly purchased variant and quantity without accessing the saved cart.</summary>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Shopping.CouponOffer>> GetDirectAvailableAsync(DTOs.Orders.DirectPurchaseInput request);

    /// <summary>Lists active shop coupons within the actor's managed shops without exposing platform or other-shop coupons.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Shopping.Coupon>> GetManagedAsync(Guid actorUserId);

    /// <summary>Returns unexpired, unexhausted offers meeting shop and minimum-spend rules for the actor's current cart or its explicitly selected variants.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="selectedProductVariantIds">Selected Product Variant Ids.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Shopping.CouponOffer>> GetAvailableAsync(Guid actorUserId, IReadOnlyList<Guid>? selectedProductVariantIds = null);

    /// <summary>Lists active coupon records for platform administration.</summary>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Shopping.Coupon>> GetAllAsync();

    /// <summary>Validates one active coupon code against order subtotal and optional shop context.</summary>
    /// <param name="code">Code.</param>
    /// <param name="subtotal">Subtotal.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="allowShopSpecific">Allow Shop Specific.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Coupon> ValidateAsync(string code, decimal subtotal, Guid? shopId, bool allowShopSpecific = false);

    /// <summary>Validates one active coupon code inside the caller's open unit of work, such as the checkout transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="code">Code.</param>
    /// <param name="subtotal">Subtotal.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="allowShopSpecific">Allow Shop Specific.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Coupon> ValidateAsync(IUnitOfWork unitOfWork, string code, decimal subtotal, Guid? shopId, bool allowShopSpecific = false);

    /// <summary>Creates a coupon after verifying platform or owning-shop permissions.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Coupon> CreateAsync(DTOs.Shopping.CouponInput request, Guid actorUserId, bool isPlatformAdmin);

    /// <summary>Updates a coupon after verifying platform or owning-shop permissions.</summary>
    /// <param name="couponId">Coupon Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.Coupon> UpdateAsync(Guid couponId, DTOs.Shopping.CouponInput request, Guid actorUserId, bool isPlatformAdmin);

    /// <summary>Soft-deletes a coupon after verifying platform or owning-shop permissions.</summary>
    /// <param name="couponId">Coupon Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid couponId, Guid actorUserId, bool isPlatformAdmin);

    /// <summary>Pages all coupons for platform administration with search, status filter and sorting.</summary>
    /// <param name="request">The page request.</param>
    /// <returns>The page of coupons with the total number of matches.</returns>
    Task<PageResult<DTOs.Shopping.Coupon>> GetPageAsync(DTOs.Validation.ActivePageInput request);

    /// <summary>Pages the coupons of the shops the actor manages with search, status filter and sorting.</summary>
    /// <param name="request">The page request.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The page of coupons with the total number of matches.</returns>
    Task<PageResult<DTOs.Shopping.Coupon>> GetManagedPageAsync(DTOs.Validation.ActivePageInput request, Guid actorUserId);
}
