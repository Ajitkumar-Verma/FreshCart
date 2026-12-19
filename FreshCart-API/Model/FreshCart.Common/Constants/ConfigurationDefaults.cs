namespace FreshCart.Common.Constants;

/// <summary>Fallback technical settings used when configuration values are omitted.</summary>
public static class ConfigurationDefaults
{
    // Authentication defaults
    public const int AccessTokenLifetimeMinutes = 30;
    public const int RefreshTokenLifetimeDays = 30;

    // Email defaults
    public const int SmtpStartTlsPort = 587;
    public const string SenderName = "FreshCart";

    // Product image defaults
    public const string ProductImageDirectory = "App_Data/ProductImages";
    public const long MaximumProductImageBytes = 5 * 1024 * 1024;

    // Payment gateway defaults
    public const string RazorpayApiBaseUrl = "https://api.razorpay.com/v1/";
}
