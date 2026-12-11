using DTOs = FreshCart.Common.Dto;
namespace FreshCart.Common.Dto.Orders;

/// <summary>Dedicated dto contract for CheckoutQuote.</summary>
public sealed class CheckoutQuote
{
    public bool RewardsEligible { get; set; }

    public int RewardsAvailable { get; set; }

    public int MaximumRewardPoints { get; set; }

    public int RewardPoints { get; set; }

    public int EstimatedPointsEarned { get; set; }

    public DTOs.Tax.CheckoutTaxSummary? Tax { get; set; }

    public decimal Subtotal { get; set; }

    public decimal DeliveryFee { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;
}
