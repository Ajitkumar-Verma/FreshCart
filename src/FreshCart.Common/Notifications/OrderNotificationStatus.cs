namespace FreshCart.Common.Notifications;

public sealed record OrderNotificationStatus(string ResourceKey)
{
    public static OrderNotificationStatus Order(byte status) => new($"order_status_{status}");

    public static OrderNotificationStatus Refund(byte status) => new($"refund_status_{status}");
}

