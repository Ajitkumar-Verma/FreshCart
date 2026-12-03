using FreshCart.Common.Constants;

namespace FreshCart.Common.Notifications;

public sealed class OrderNotificationStatus
{
    public string ResourceKey { get; set; } = string.Empty;

    public static OrderNotificationStatus Order(byte status) => new() { ResourceKey = OrderNotificationMessages.OrderStatusPrefix + status };

    public static OrderNotificationStatus Refund(byte status) => new() { ResourceKey = OrderNotificationMessages.RefundStatusPrefix + status };
}

