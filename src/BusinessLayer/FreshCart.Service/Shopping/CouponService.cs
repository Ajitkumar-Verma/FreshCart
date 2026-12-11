using System.Data;
using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IService.Orders;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Shopping;

namespace FreshCart.Service.Shopping;
public sealed class CouponService(
    ICouponRepository coupons,
    IShopRepository shops,
    IUnitOfWork unitOfWork,
    ICartRepository carts,
    IDirectPurchaseService directPurchases,
    IMapper mapper,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), ICouponService
{
    public async Task<IReadOnlyList<Entities.Shopping.Coupon>> GetManagedAsync(Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var shopIds = (await shops.GetManagedByUserAsync(actorUserId, cancellationToken)).Select(shop => shop.Id).ToHashSet();

        return (await coupons.GetAllAsync(cancellationToken)).Where(coupon => coupon.ShopId.HasValue && shopIds.Contains(coupon.ShopId.Value)).ToArray();
    }

    public async Task<IReadOnlyList<Entities.Shopping.CouponOffer>> GetAvailableAsync(Guid actorUserId, CancellationToken cancellationToken = default, IReadOnlyList<Guid>? selectedProductVariantIds = null)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var cart = await carts.GetByUserIdAsync(actorUserId, cancellationToken);
        if (cart is null)
            return Array.Empty<Entities.Shopping.CouponOffer>();
        var items = CartSelection.Apply(await carts.GetItemsAsync(cart.Id, cancellationToken), selectedProductVariantIds).Where(item => item.IsAvailable && item.Quantity > 0).ToArray();

        return await BuildOffersAsync(items, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Shopping.CouponOffer>> GetDirectAvailableAsync(DTOs.Orders.DirectPurchaseInput request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var item = await directPurchases.GetItemAsync(request, cancellationToken);

        return await BuildOffersAsync(new[] { item }, cancellationToken);
    }

    private async Task<IReadOnlyList<Entities.Shopping.CouponOffer>> BuildOffersAsync(Entities.Shopping.CartItem[] items, CancellationToken cancellationToken)
    {
        var currencies = items.Select(item => item.CurrencyCode).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (items.Length == 0 || currencies.Length != 1 || string.IsNullOrWhiteSpace(currencies[0]))
            return Array.Empty<Entities.Shopping.CouponOffer>();
        var now = DateTime.UtcNow;
        var offers = new List<Entities.Shopping.CouponOffer>();
        foreach (var coupon in await coupons.GetOfferCandidatesAsync(cancellationToken))
        {
            if (!coupon.IsActive || coupon.StartsAt > now || coupon.EndsAt <= now || coupon.UsageLimit.HasValue && coupon.UsageCount >= coupon.UsageLimit.Value)
                continue;
            var eligibleSubtotal = items.Where(item => !coupon.ShopId.HasValue || item.ShopId == coupon.ShopId.Value).Sum(item => decimal.Round(item.UnitPrice * item.Quantity, 2, MidpointRounding.AwayFromZero));
            if (eligibleSubtotal <= 0 || eligibleSubtotal < coupon.MinimumOrder)
                continue;
            var discount = coupon.DiscountType == DiscountTypes.Percentage ? decimal.Round(eligibleSubtotal * coupon.DiscountValue / 100m, 2, MidpointRounding.AwayFromZero) : coupon.DiscountValue;
            offers.Add(new Entities.Shopping.CouponOffer
            {
                Id = coupon.Id,
                Code = coupon.Code,
                ShopId = coupon.ShopId,
                ShopName = coupon.ShopName,
                DiscountType = coupon.DiscountType,
                DiscountValue = coupon.DiscountValue,
                MinimumOrder = coupon.MinimumOrder,
                EndsAt = coupon.EndsAt,
                EligibleSubtotal = eligibleSubtotal,
                EstimatedDiscount = Math.Min(discount, eligibleSubtotal),
                CurrencyCode = currencies[0].ToUpperInvariant()
            });
        }

        return offers.OrderByDescending(offer => offer.EstimatedDiscount).ThenBy(offer => offer.Code).ToArray();
    }

    public async Task<IReadOnlyList<Entities.Shopping.Coupon>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await coupons.GetAllAsync(cancellationToken);
    }

    public async Task<Entities.Shopping.Coupon> ValidateAsync(string code, decimal subtotal, Guid? shopId, CancellationToken cancellationToken = default, bool allowShopSpecific = false)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (string.IsNullOrWhiteSpace(code) || subtotal < 0)
            throw new ValidationAppException();
        var coupon = await coupons.GetByCodeAsync(code.Trim().ToUpperInvariant(), cancellationToken) ?? throw new NotFoundAppException();
        var now = DateTime.UtcNow;
        if (!coupon.IsActive || coupon.StartsAt > now || coupon.EndsAt <= now || subtotal < coupon.MinimumOrder)
            throw new ConflictAppException(AppErrorCodes.CouponNotValid);
        if (coupon.ShopId.HasValue && (shopId.HasValue ? coupon.ShopId != shopId : !allowShopSpecific))
            throw new ConflictAppException(AppErrorCodes.CouponShopMismatch);

        return coupon;
    }

    public async Task<Entities.Shopping.Coupon> CreateAsync(DTOs.Shopping.CouponInput request, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureCanManageAsync(request.ShopId, actorUserId, isPlatformAdmin, cancellationToken);
        ValidateRequest(request);
        var code = request.Code.Trim().ToUpperInvariant();
        if (await coupons.GetByCodeAsync(code, cancellationToken)is not null)
            throw new ConflictAppException(AppErrorCodes.CouponCodeExists);

        return await CreateCouponAndReadAsync(BuildCoupon(request, UnitOfWork.GeneratePrimaryKey(), code), actorUserId, cancellationToken);
    }

    public async Task<Entities.Shopping.Coupon> UpdateAsync(Guid couponId, DTOs.Shopping.CouponInput request, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var current = await coupons.GetByIdAsync(couponId, cancellationToken) ?? throw new NotFoundAppException();
        await EnsureCanManageAsync(current.ShopId, actorUserId, isPlatformAdmin, cancellationToken);
        await EnsureCanManageAsync(request.ShopId, actorUserId, isPlatformAdmin, cancellationToken);
        ValidateRequest(request);
        var code = request.Code.Trim().ToUpperInvariant();
        var existing = await coupons.GetByCodeAsync(code, cancellationToken);
        if (existing is not null && existing.Id != couponId)
            throw new ConflictAppException(AppErrorCodes.CouponCodeExists);

        return await UpdateCouponAndReadAsync(BuildCoupon(request, couponId, code), actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteAsync(Guid couponId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var coupon = await coupons.GetByIdAsync(couponId, cancellationToken) ?? throw new NotFoundAppException();
        await EnsureCanManageAsync(coupon.ShopId, actorUserId, isPlatformAdmin, cancellationToken);
        if (!await coupons.SoftDeleteAsync(couponId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    private async Task EnsureCanManageAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken)
    {
        if (isPlatformAdmin)
            return;
        if (!shopId.HasValue || !await shops.CanManageAsync(shopId.Value, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
    }

    private static void ValidateRequest(DTOs.Shopping.CouponInput request)
    {
        if (string.IsNullOrWhiteSpace(request.Code) || request.StartsAt == default || request.EndsAt <= request.StartsAt || request.DiscountValue <= 0 || request.MinimumOrder < 0 || request.DiscountType > 1 || request.DiscountType == 0 && request.DiscountValue > 100)
            throw new ValidationAppException();
    }

    private Entities.Shopping.Coupon BuildCoupon(DTOs.Shopping.CouponInput request, Guid id, string code)
    {
        var entity = mapper.Map<DTOs.Shopping.CouponInput, Entities.Shopping.Coupon>(request);
        entity.Id = id;
        entity.Code = code;

        return entity;
    }

    private async Task<Entities.Shopping.Coupon> CreateCouponAndReadAsync(Entities.Shopping.Coupon coupon, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await coupons.CreateAsync(coupon, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Shopping.Coupon result = Guard.Found(await coupons.GetByIdAsync(coupon.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Shopping.Coupon?> UpdateCouponAndReadAsync(Entities.Shopping.Coupon coupon, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await coupons.GetByIdAsync(coupon.Id, cancellationToken));

            var changed = await coupons.UpdateAsync(coupon, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Shopping.Coupon? result = Guard.Found(await coupons.GetByIdAsync(coupon.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }
}
