namespace FreshCart.Repository;
public static class OrderRevisionsProcedures
{
    public const string ProposalCreate = "dbo.Substitution_Create";
    public const string ProposalList = "dbo.Substitution_List";
    public const string ProposalDecide = "dbo.Substitution_Decide";
    public const string GetVersion = "dbo.OrderDocument_GetVersion";
    public const string ReceiptCreate = "dbo.OrderBalanceReceipt_Create";
    public const string ReceiptTotal = "dbo.OrderBalanceReceipt_Total";
    public const string Create = "dbo.OrderRevision_Create";
    public const string Totals = "dbo.Order_ReviseTotals";
    public const string Item = "dbo.OrderItem_Revise";
    public const string PendingCash = "dbo.Payment_RevisePendingCash";
}
