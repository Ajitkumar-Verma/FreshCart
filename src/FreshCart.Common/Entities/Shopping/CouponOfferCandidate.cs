using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Shopping;
public sealed class CouponOfferCandidate : Entities.Shopping.Coupon
{
    public string? ShopName { get; set; }

    public long UsageCount { get; set; }
}
