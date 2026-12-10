namespace FreshCart.Repository;
public static class PurchaseReliabilityProcedures
{
    public const string OrderOwner = "dbo.Purchase_OrderOwner";
    public const string AttemptGet = "dbo.Purchase_AttemptGet";
    public const string AttemptCreate = "dbo.Purchase_AttemptCreate";
    public const string AttemptAcquire = "dbo.Purchase_AttemptAcquire";
    public const string AttemptSetState = "dbo.Purchase_AttemptSetState";
    public const string WebhookGet = "dbo.Purchase_WebhookGet";
    public const string WebhookCreate = "dbo.Purchase_WebhookCreate";
    public const string PaymentGetGateway = "dbo.Purchase_PaymentGetGateway";
    public const string PaymentCandidates = "dbo.Purchase_PaymentCandidates";
    public const string PaymentChecked = "dbo.Purchase_PaymentChecked";
}
