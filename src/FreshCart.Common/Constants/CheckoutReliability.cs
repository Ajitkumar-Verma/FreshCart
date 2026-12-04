namespace FreshCart.Common.Constants;

public static class CheckoutReliability
{
    public const byte Processing = 0;
    public const byte Retryable = 1;
    public const byte Uncertain = 2;
    public const byte GatewayReady = 3;
    public const byte Completed = 4;
    public const int ReconciliationBatchSize = 20;
    public const int ReconciliationIntervalSeconds = 30;
    public const int MaximumEventIdLength = 128;
    public const int LeaseMinutes = 3;
    public const int WebhookMaximumBytes = 262144;
    public const string WebhookSignatureHeader = "X-Razorpay-Signature";
    public const string WebhookEventHeader = "X-Razorpay-Event-Id";
    public const string Captured = "captured";
    public const string PaymentCapturedEvent = "payment.captured";
    public const string OrderPaidEvent = "order.paid";
}
