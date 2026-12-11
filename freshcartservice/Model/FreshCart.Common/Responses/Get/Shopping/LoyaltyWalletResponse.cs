using ResponseDTOs = FreshCart.Common.Responses;

namespace FreshCart.Common.Responses.Get.Shopping;

/// <summary>Dedicated response contract for LoyaltyWallet.</summary>
public sealed class LoyaltyWalletResponse
{
    public long Balance { get; set; }

    public int AvailablePoints { get; set; }

    public int SpendPerPoint { get; set; }

    public int RedemptionPercent { get; set; }

    public bool PointsExpire { get; set; }

    public IReadOnlyList<ResponseDTOs.Get.Shopping.LoyaltyEntryResponse> Entries { get; set; } = Array.Empty<ResponseDTOs.Get.Shopping.LoyaltyEntryResponse>();
}
