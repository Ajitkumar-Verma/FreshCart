namespace FreshCart.Common.Shopping;

public sealed class CouponOfferCandidate : Coupon
{
    public string? ShopName { get; set; }

    public long UsageCount { get; set; }
}
