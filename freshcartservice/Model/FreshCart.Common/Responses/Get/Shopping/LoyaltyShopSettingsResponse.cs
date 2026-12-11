namespace FreshCart.Common.Responses.Get.Shopping;

/// <summary>Dedicated response contract for LoyaltyShopSettings.</summary>
public sealed class LoyaltyShopSettingsResponse
{
    public bool Enabled { get; set; }

    public bool CanEdit { get; set; }
}
