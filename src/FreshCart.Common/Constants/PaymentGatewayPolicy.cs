namespace FreshCart.Common.Constants;

public static class PaymentGatewayPolicy
{
    public const decimal MinimumAmount = 1m;
    public const decimal MaximumAmount = 9999999999m;
    public const string CurrencyCode = "INR";
    public const int TimeoutSeconds = 30;
}
