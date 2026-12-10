namespace FreshCart.Repository;
public static class RefundsProcedures
{
    public const string GetByOrder = "dbo.Refund_GetByOrder";
    public const string GetById = "dbo.Refund_GetById";
    public const string GetPending = "dbo.Refund_GetPending";
    public const string GetReservedAmount = "dbo.Refund_GetReservedAmount";
    public const string GetCompletedAmount = "dbo.Refund_GetCompletedAmount";
    public const string Create = "dbo.Refund_Create";
    public const string Settle = "dbo.Refund_Settle";
}
