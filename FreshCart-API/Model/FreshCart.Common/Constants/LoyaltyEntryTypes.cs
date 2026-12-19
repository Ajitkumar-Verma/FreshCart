namespace FreshCart.Common.Constants;
/// <summary>The reward points history filters: points earned (above 0) and points used (below 0).</summary>
public static class LoyaltyEntryTypes
{
    public const string Earned = "earned";
    public const string Used = "used";

    public static readonly IReadOnlyList<string> All = [Earned, Used];
}
