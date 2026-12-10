using FreshCart.Common.Responses.Get.Shopping;

namespace FreshCart.Common.Shopping;
public sealed class LoyaltyWallet
{
    public long Balance { get; set; }

    public int AvailablePoints { get; set; }

    public int SpendPerPoint { get; set; }

    public int RedemptionPercent { get; set; }

    public bool PointsExpire { get; set; }

    public IReadOnlyList<LoyaltyEntryResponse> Entries { get; set; } = Array.Empty<LoyaltyEntryResponse>();
}
