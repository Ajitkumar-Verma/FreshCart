using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Shopping;
public interface ICouponService
{
    /// <summary>Returns eligible offers for one directly purchased variant and quantity without accessing the saved cart.</summary>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.CouponOffer>> GetDirectAvailableAsync(DTOs.Orders.DirectPurchaseInput request, CancellationToken cancellationToken = default);

    /// <summary>Lists active shop coupons within the actor's managed shops without exposing platform or other-shop coupons.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.Coupon>> GetManagedAsync(Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Returns unexpired, unexhausted offers meeting shop and minimum-spend rules for the actor's current cart or its explicitly selected variants.</summary>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <param name="selectedProductVariantIds">Selected Product Variant Ids.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.CouponOffer>> GetAvailableAsync(Guid actorUserId, CancellationToken cancellationToken = default, IReadOnlyList<Guid>? selectedProductVariantIds = null);

    /// <summary>Lists active coupon records for platform administration.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Shopping.Coupon>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Validates one active coupon code against order subtotal and optional shop context.</summary>
    /// <param name="code">Code.</param>
    /// <param name="subtotal">Subtotal.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <param name="allowShopSpecific">Allow Shop Specific.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Coupon> ValidateAsync(string code, decimal subtotal, Guid? shopId, CancellationToken cancellationToken = default, bool allowShopSpecific = false);

    /// <summary>Creates a coupon after verifying platform or owning-shop permissions.</summary>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Coupon> CreateAsync(DTOs.Shopping.CouponInput request, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);

    /// <summary>Updates a coupon after verifying platform or owning-shop permissions.</summary>
    /// <param name="couponId">Coupon Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.Coupon> UpdateAsync(Guid couponId, DTOs.Shopping.CouponInput request, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes a coupon after verifying platform or owning-shop permissions.</summary>
    /// <param name="couponId">Coupon Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteAsync(Guid couponId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);
}
