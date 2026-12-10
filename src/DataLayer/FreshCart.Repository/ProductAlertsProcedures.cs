namespace FreshCart.Repository;
public static class ProductAlertsProcedures
{
    public const string GetMine = "dbo.ProductAlert_GetMine";
    public const string GetState = "dbo.ProductAlert_GetState";
    public const string GetDue = "dbo.ProductAlert_GetDue";
    public const string Create = "dbo.ProductAlert_Create";
    public const string Update = "dbo.ProductAlert_Update";
    public const string Delete = "dbo.ProductAlert_Delete";
    public const string DeleteAll = "dbo.ProductAlert_DeleteAll";
    public const string Observe = "dbo.ProductAlert_Observe";
    public const string Notify = "dbo.Notification_CreateProductAlert";
}
