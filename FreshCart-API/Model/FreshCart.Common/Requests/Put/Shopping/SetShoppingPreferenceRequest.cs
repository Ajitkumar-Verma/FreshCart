namespace FreshCart.Common.Requests.Put.Shopping;

/// <summary>Dedicated input contract for ShoppingPreference.</summary>
public sealed class SetShoppingPreferenceRequest
{
    public bool RecommendationsEnabled { get; set; }
}
