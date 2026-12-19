using FreshCart.Common.Contracts;
using System.Data;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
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
    ICoreServices coreServices,
    ICouponRepository coupons,
    IShopRepository shops,
    ICartRepository carts,
    IDirectPurchaseService directPurchases) : ServiceBase(coreServices), ICouponService
{
    public async Task<IReadOnlyList<DTOs.Shopping.Coupon>> GetManagedAsync(Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var shopIds = (await shops.GetManagedByUserAsync(unitOfWork, actorUserId)).Select(shop => shop.Id).ToHashSet();

        var managed = (await coupons.GetAllAsync(unitOfWork)).Where(coupon => coupon.ShopId.HasValue && shopIds.Contains(coupon.ShopId.Value)).ToArray();

        return Mapper.Map<IReadOnlyList<Entities.Shopping.Coupon>, IReadOnlyList<DTOs.Shopping.Coupon>>(managed);
    }

    public async Task<IReadOnlyList<DTOs.Shopping.CouponOffer>> GetAvailableAsync(Guid actorUserId, IReadOnlyList<Guid>? selectedProductVariantIds = null)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        var cart = await carts.GetByUserIdAsync(unitOfWork, actorUserId);
        if (cart is null)
        {
            return Array.Empty<DTOs.Shopping.CouponOffer>();
        }

        var items = CartSelection.Apply(await carts.GetItemsAsync(unitOfWork, cart.Id), selectedProductVariantIds).Where(item => item.IsAvailable && item.Quantity > 0).ToArray();

        return Mapper.Map<IReadOnlyList<Entities.Shopping.CouponOffer>, IReadOnlyList<DTOs.Shopping.CouponOffer>>(await BuildOffersAsync(unitOfWork, items));
    }

    public async Task<IReadOnlyList<DTOs.Shopping.CouponOffer>> GetDirectAvailableAsync(DTOs.Orders.DirectPurchaseInput request)
    {
        var item = await directPurchases.GetItemAsync(request);

        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<Entities.Shopping.CouponOffer>, IReadOnlyList<DTOs.Shopping.CouponOffer>>(await BuildOffersAsync(unitOfWork, new[] { Mapper.Map<Entities.Shopping.CartItem>(item) }));
    }

    public async Task<IReadOnlyList<DTOs.Shopping.Coupon>> GetAllAsync()
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<Entities.Shopping.Coupon>, IReadOnlyList<DTOs.Shopping.Coupon>>(await coupons.GetAllAsync(unitOfWork));
    }

    public async Task<DTOs.Shopping.Coupon> ValidateAsync(string code, decimal subtotal, Guid? shopId, bool allowShopSpecific = false)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await ValidateAsync(unitOfWork, code, subtotal, shopId, allowShopSpecific);
    }

    public async Task<DTOs.Shopping.Coupon> ValidateAsync(IUnitOfWork unitOfWork, string code, decimal subtotal, Guid? shopId, bool allowShopSpecific = false)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(code) || subtotal < 0, AppErrorCodes.Validation);

        var coupon = Guard.Found(await coupons.GetByCodeAsync(unitOfWork, code.Trim().ToUpperInvariant()));
        var now = Clock.GetUtcNow().UtcDateTime;
        Guard.ThrowIf<ConflictAppException>(!coupon.IsActive || coupon.StartsAt > now || coupon.EndsAt <= now || subtotal < coupon.MinimumOrder, AppErrorCodes.CouponNotValid);
        Guard.ThrowIf<ConflictAppException>(coupon.ShopId.HasValue && (shopId.HasValue ? coupon.ShopId != shopId : !allowShopSpecific), AppErrorCodes.CouponShopMismatch);

        return Mapper.Map<Entities.Shopping.Coupon, DTOs.Shopping.Coupon>(coupon);
    }

    public async Task<DTOs.Shopping.Coupon> CreateAsync(DTOs.Shopping.CouponInput request, Guid actorUserId, bool isPlatformAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureCanManageAsync(unitOfWork, request.ShopId, actorUserId, isPlatformAdmin);
            ValidateRequest(request);

            var code = request.Code.Trim().ToUpperInvariant();
            Guard.ThrowIf<ConflictAppException>(await coupons.GetByCodeAsync(unitOfWork, code) is not null, AppErrorCodes.CouponCodeExists);

            var coupon = BuildCoupon(request, unitOfWork.GeneratePrimaryKey(), code);
            Guard.ThrowIfNot<ConflictAppException>(await coupons.CreateAsync(unitOfWork, coupon, actorUserId), AppErrorCodes.Conflict);

            var result = Guard.Found(await coupons.GetByIdAsync(unitOfWork, coupon.Id));

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Coupon, DTOs.Shopping.Coupon>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Shopping.Coupon> UpdateAsync(Guid couponId, DTOs.Shopping.CouponInput request, Guid actorUserId, bool isPlatformAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var current = Guard.Found(await coupons.GetByIdAsync(unitOfWork, couponId));

            await EnsureCanManageAsync(unitOfWork, current.ShopId, actorUserId, isPlatformAdmin);
            await EnsureCanManageAsync(unitOfWork, request.ShopId, actorUserId, isPlatformAdmin);
            ValidateRequest(request);

            var code = request.Code.Trim().ToUpperInvariant();
            var existing = await coupons.GetByCodeAsync(unitOfWork, code);
            Guard.ThrowIf<ConflictAppException>(existing is not null && existing.Id != couponId, AppErrorCodes.CouponCodeExists);

            var coupon = BuildCoupon(request, couponId, code);
            Guard.ThrowIfNot<NotFoundAppException>(await coupons.UpdateAsync(unitOfWork, coupon, actorUserId), AppErrorCodes.NotFound);

            var result = Guard.Found(await coupons.GetByIdAsync(unitOfWork, couponId));

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Coupon, DTOs.Shopping.Coupon>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid couponId, Guid actorUserId, bool isPlatformAdmin)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            var coupon = Guard.Found(await coupons.GetByIdAsync(unitOfWork, couponId));

            await EnsureCanManageAsync(unitOfWork, coupon.ShopId, actorUserId, isPlatformAdmin);

            Guard.ThrowIfNot<NotFoundAppException>(await coupons.SoftDeleteAsync(unitOfWork, couponId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Builds the coupon offers a set of cart items qualifies for, best discount first.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="items">Cart items the offers are calculated for.</param>
    /// <returns>The eligible offers, or none when the items mix currencies or are empty.</returns>
    private async Task<IReadOnlyList<Entities.Shopping.CouponOffer>> BuildOffersAsync(IUnitOfWork unitOfWork, Entities.Shopping.CartItem[] items)
    {
        var currencies = items.Select(item => item.CurrencyCode).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        if (items.Length == 0 || currencies.Length != 1 || string.IsNullOrWhiteSpace(currencies[0]))
        {
            return Array.Empty<Entities.Shopping.CouponOffer>();
        }

        var now = Clock.GetUtcNow().UtcDateTime;
        var offers = new List<Entities.Shopping.CouponOffer>();
        foreach (var coupon in await coupons.GetOfferCandidatesAsync(unitOfWork))
        {
            if (!coupon.IsActive || coupon.StartsAt > now || coupon.EndsAt <= now || coupon.UsageLimit.HasValue && coupon.UsageCount >= coupon.UsageLimit.Value)
            {
                continue;
            }

            var eligibleSubtotal = items.Where(item => !coupon.ShopId.HasValue || item.ShopId == coupon.ShopId.Value).Sum(item => decimal.Round(item.UnitPrice * item.Quantity, 2, MidpointRounding.AwayFromZero));
            if (eligibleSubtotal <= 0 || eligibleSubtotal < coupon.MinimumOrder)
            {
                continue;
            }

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

    /// <summary>Confirms the actor may manage coupons for the shop, or any coupon as a platform administrator.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="shopId">Shop the coupon belongs to, or null for a platform coupon.</param>
    /// <param name="actorUserId">User performing the operation.</param>
    /// <param name="isPlatformAdmin">True when the actor is a platform administrator.</param>
    /// <returns>A task that completes when access is confirmed.</returns>
    private async Task EnsureCanManageAsync(IUnitOfWork unitOfWork, Guid? shopId, Guid actorUserId, bool isPlatformAdmin)
    {
        if (isPlatformAdmin)
        {
            return;
        }

        Guard.ThrowIf<ForbiddenAppException>(!shopId.HasValue || !await shops.CanManageAsync(unitOfWork, shopId.Value, actorUserId), AppErrorCodes.Forbidden);
    }

    /// <summary>Checks the coupon request against the coupon business rules.</summary>
    /// <param name="request">Coupon input to validate.</param>
    private static void ValidateRequest(DTOs.Shopping.CouponInput request)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(request.Code) || request.StartsAt == default || request.EndsAt <= request.StartsAt || request.DiscountValue <= 0 || request.MinimumOrder < 0 || request.DiscountType > 1 || request.DiscountType == 0 && request.DiscountValue > 100, AppErrorCodes.Validation);
    }

    /// <summary>Maps a coupon request to a coupon entity with its key and normalised code.</summary>
    /// <param name="request">Coupon input.</param>
    /// <param name="id">Coupon primary key.</param>
    /// <param name="code">Normalised coupon code.</param>
    /// <returns>The coupon entity.</returns>
    private Entities.Shopping.Coupon BuildCoupon(DTOs.Shopping.CouponInput request, Guid id, string code)
    {
        var entity = Mapper.Map<DTOs.Shopping.CouponInput, Entities.Shopping.Coupon>(request);
        entity.Id = id;
        entity.Code = code;

        return entity;
    }

    public async Task<PageResult<DTOs.Shopping.Coupon>> GetPageAsync(DTOs.Validation.ActivePageInput request)
    {
        return await GetCouponPageAsync(request, null);
    }

    public async Task<PageResult<DTOs.Shopping.Coupon>> GetManagedPageAsync(DTOs.Validation.ActivePageInput request, Guid actorUserId)
    {
        return await GetCouponPageAsync(request, actorUserId);
    }

    /// <summary>Reads one page of coupons for all shops or for the shops one user manages.</summary>
    /// <param name="request">The page request.</param>
    /// <param name="managedByUserId">The user whose managed shops limit the list, or null for every coupon.</param>
    /// <returns>The page of coupons with the total number of matches.</returns>
    private async Task<PageResult<DTOs.Shopping.Coupon>> GetCouponPageAsync(DTOs.Validation.ActivePageInput request, Guid? managedByUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.Coupons);
        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await coupons.GetPageAsync(unitOfWork, page, managedByUserId, request.IsActive);

        return rows.Map(row => Mapper.Map<DTOs.Shopping.Coupon>(row));
    }
}
