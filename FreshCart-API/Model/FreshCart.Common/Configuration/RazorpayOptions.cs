namespace FreshCart.Common.Configuration;
public sealed class RazorpayOptions
{
    public const string SectionName = "Razorpay";
    public string KeyId { get; set; } = string.Empty;

    public string KeySecret { get; set; } = string.Empty;

    public string WebhookSecret { get; set; } = string.Empty;

    public string ApiBaseUrl { get; set; } = ConfigurationDefaults.RazorpayApiBaseUrl;
}
