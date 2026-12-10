namespace FreshCart.Repository;
public static class TaxProcedures
{
    public const string ProductGet = "dbo.ProductTax_Get";
    public const string ProductGetByVariant = "dbo.ProductTax_GetByVariant";
    public const string ProductCreate = "dbo.ProductTax_Create";
    public const string ProductUpdate = "dbo.ProductTax_Update";
    public const string BranchGet = "dbo.BranchTax_Get";
    public const string BranchCreate = "dbo.BranchTax_Create";
    public const string BranchUpdate = "dbo.BranchTax_Update";
}
