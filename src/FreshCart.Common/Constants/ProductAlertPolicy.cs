namespace FreshCart.Common.Constants;

public static class ProductAlertPolicy
{
    public const int MaximumSubscriptions = 100;
    public const int PollSeconds = 60;
    public const int BatchSize = 100;
    public const int CheckMinutes = 5;
    public const int CooldownHours = 24;
    public const string Title = "product_alert_title";
    public const string StockMessage = "product_alert_stock";
    public const string PriceMessage = "product_alert_price";
}
