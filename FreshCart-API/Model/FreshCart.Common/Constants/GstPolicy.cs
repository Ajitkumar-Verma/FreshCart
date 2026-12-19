namespace FreshCart.Common.Constants;
public static class GstPolicy
{
    public const string StateCodePattern = "^(0[1-9]|[12][0-9]|3[0-8])$";
    public const string GstinPattern = "^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$";
    public const string HsnPattern = "^[0-9]{4}([0-9]{2})?([0-9]{2})?$";
    public const string SacPattern = "^[0-9]{6}$";
    public const decimal MaximumRate = 100m;
    public const string CurrencyCode = "INR";
    public const string DeliveryLineName = "Delivery";
    public static bool UsesUtgst(string stateCode)
    {
        return stateCode is "04" or "26" or "31" or "35" or "38";
    }
}
