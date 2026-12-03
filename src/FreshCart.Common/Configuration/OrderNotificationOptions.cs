namespace FreshCart.Common.Configuration;

public sealed class OrderNotificationOptions
{
    public const string SectionName = "OrderNotifications";

    public string Language { get; set; } = "en";

    public string? FrontendUrl { get; set; }
}

