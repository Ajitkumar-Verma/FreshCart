namespace FreshCart.Common.Constants;
public static class OrderStatusNames
{
    public static string GetResourceKey(byte status)
    {
        return status switch
        {
            OrderStatuses.New or OrderStatuses.Confirmed or OrderStatuses.Preparing or OrderStatuses.Ready or OrderStatuses.OutForDelivery or OrderStatuses.Delivered or OrderStatuses.Cancelled => OrderNotificationMessages.OrderStatusPrefix + status,
            _ => OrderDocumentMessages.Unknown
        };
    }

    public static string PaymentResourceKey(byte status)
    {
        return status switch
        {
            PaymentStatuses.Pending or PaymentStatuses.Paid or PaymentStatuses.Cancelled or PaymentStatuses.Failed or PaymentStatuses.PartiallyRefunded or PaymentStatuses.Refunded => OrderNotificationMessages.PaymentStatusPrefix + status,
            _ => OrderDocumentMessages.Unknown
        };
    }
}
