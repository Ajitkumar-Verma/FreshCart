namespace FreshCart.Repository;
public static class InventoryProcedures
{
    public const string SetReorderLevel = "dbo.Inventory_SetReorderLevel";
    public const string UpdateQuantity = "dbo.Inventory_UpdateQuantity";
    public const string CreateStockMovement = "dbo.StockMovement_Create";
    public const string GetByShop = "dbo.Inventory_GetByShop";
    public const string GetLowStockByShop = "dbo.Inventory_GetLowStockByShop";
    public const string GetById = "dbo.Inventory_GetById";
    public const string GetByBranchAndVariant = "dbo.Inventory_GetByBranchAndVariant";
    public const string Create = "dbo.Inventory_Create";
}
