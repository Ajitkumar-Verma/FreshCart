using ResponseDTOs = FreshCart.Common.Responses;
namespace FreshCart.Common.Responses.Get.Orders;

/// <summary>Dedicated response contract for CheckoutQuote.</summary>
public sealed class CheckoutQuoteResponse
{
    public bool RewardsEligible { get; set; }

    public int RewardsAvailable { get; set; }

    public int MaximumRewardPoints { get; set; }

    public int RewardPoints { get; set; }

    public int EstimatedPointsEarned { get; set; }

    public ResponseDTOs.Get.Tax.CheckoutTaxSummaryResponse? Tax { get; set; }

    public decimal Subtotal { get; set; }

    public decimal DeliveryFee { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;
}
