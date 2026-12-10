namespace FreshCart.Repository;
public static class DisputesProcedures
{
    public const string Exists = "dbo.OrderDispute_Exists";
    public const string Create = "dbo.OrderDispute_Create";
    public const string GetPending = "dbo.OrderDispute_GetPending";
    public const string Resolve = "dbo.OrderDispute_Resolve";
}
