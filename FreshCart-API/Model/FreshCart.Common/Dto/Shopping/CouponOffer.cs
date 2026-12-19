namespace FreshCart.Common.Dto.Shopping;

/// <summary>Dedicated dto contract for CouponOffer.</summary>
public sealed class CouponOffer
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public Guid? ShopId { get; set; }

    public string? ShopName { get; set; }

    public byte DiscountType { get; set; }

    public decimal DiscountValue { get; set; }

    public decimal MinimumOrder { get; set; }

    public DateTime EndsAt { get; set; }

    public decimal EligibleSubtotal { get; set; }

    public decimal EstimatedDiscount { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;
}
