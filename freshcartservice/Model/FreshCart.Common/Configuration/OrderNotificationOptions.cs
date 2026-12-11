namespace FreshCart.Common.Configuration;
public sealed class OrderNotificationOptions
{
    public const string SectionName = "OrderNotifications";
    public string Language { get; set; } = ApplicationLanguages.English;

    public string? FrontendUrl { get; set; }
}
