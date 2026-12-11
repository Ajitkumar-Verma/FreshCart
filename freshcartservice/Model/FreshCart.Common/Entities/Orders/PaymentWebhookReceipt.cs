namespace FreshCart.Common.Entities.Orders;
public sealed class PaymentWebhookReceipt
{
    public string EventId { get; set; } = string.Empty;

    public string BodyHash { get; set; } = string.Empty;
}
