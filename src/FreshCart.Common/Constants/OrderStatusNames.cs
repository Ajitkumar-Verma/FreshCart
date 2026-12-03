namespace FreshCart.Common.Constants;

public static class OrderStatusNames
{
    public static string Get(byte status) => status switch
    {
        OrderStatuses.New => "New",
        OrderStatuses.Confirmed => "Confirmed",
        OrderStatuses.Preparing => "Preparing",
        OrderStatuses.Ready => "Ready",
        OrderStatuses.OutForDelivery => "Out for delivery",
        OrderStatuses.Delivered => "Delivered",
        OrderStatuses.Cancelled => "Cancelled",
        _ => "Unknown"
    };

    public static string Payment(byte status) => status switch
    {
        PaymentStatuses.Pending => "Pending",
        PaymentStatuses.Paid => "Paid",
        PaymentStatuses.Cancelled => "Cancelled",
        PaymentStatuses.Failed => "Failed",
        PaymentStatuses.PartiallyRefunded => "Partially refunded",
        PaymentStatuses.Refunded => "Refunded",
        _ => "Unknown"
    };
}

