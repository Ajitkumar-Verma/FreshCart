using DTOs = FreshCart.Common.Dto;

namespace FreshCart.Common.Dto.Shopping;

/// <summary>Dedicated dto contract for LoyaltyWallet.</summary>
public sealed class LoyaltyWallet
{
    public long Balance { get; set; }

    public int AvailablePoints { get; set; }

    public int SpendPerPoint { get; set; }

    public int RedemptionPercent { get; set; }

    public bool PointsExpire { get; set; }

    public IReadOnlyList<DTOs.Shopping.LoyaltyEntry> Entries { get; set; } = Array.Empty<DTOs.Shopping.LoyaltyEntry>();
}
