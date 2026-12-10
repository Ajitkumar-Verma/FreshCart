namespace FreshCart.Repository;
public static class LoyaltyProcedures
{
    public const string Balance = "dbo.Loyalty_Balance";
    public const string Ledger = "dbo.Loyalty_Ledger";
    public const string Append = "dbo.Loyalty_Append";
    public const string Track = "dbo.Loyalty_Track";
    public const string Due = "dbo.Loyalty_GetDue";
    public const string State = "dbo.Loyalty_OrderState";
    public const string NextCheck = "dbo.Loyalty_SetNextCheck";
    public const string ShopGet = "dbo.Loyalty_ShopGet";
    public const string ShopCreate = "dbo.Loyalty_ShopCreate";
    public const string ShopUpdate = "dbo.Loyalty_ShopUpdate";
}
