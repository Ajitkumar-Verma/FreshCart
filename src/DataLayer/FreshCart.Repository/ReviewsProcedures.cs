namespace FreshCart.Repository;
public static class ReviewsProcedures
{
    public const string GetById = "dbo.Review_GetById";
    public const string GetByProduct = "dbo.Review_GetByProduct";
    public const string GetByOrderItem = "dbo.Review_GetByOrderItem";
    public const string CanReviewOrderItem = "dbo.Review_CanReviewOrderItem";
    public const string Create = "dbo.Review_Create";
    public const string Update = "dbo.Review_Update";
    public const string SetPublished = "dbo.Review_SetPublished";
    public const string SoftDelete = "dbo.Review_SoftDelete";
    public const string ReportExists = "dbo.ReviewReport_Exists";
    public const string ReportCreate = "dbo.ReviewReport_Create";
    public const string ReportGetPending = "dbo.ReviewReport_GetPending";
    public const string ReportResolve = "dbo.ReviewReport_Resolve";
}
