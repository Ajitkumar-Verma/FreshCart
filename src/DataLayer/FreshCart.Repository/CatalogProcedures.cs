namespace FreshCart.Repository;
public static class CatalogProcedures
{
    public const string CategoryGetAll = "dbo.Category_GetAll";
    public const string CategoryGetAllForManagement = "dbo.Category_GetAllForManagement";
    public const string CategoryGetById = "dbo.Category_GetById";
    public const string CategoryGetByIdForManagement = "dbo.Category_GetByIdForManagement";
    public const string CategoryGetBySlug = "dbo.Category_GetBySlug";
    public const string CategoryExists = "dbo.Category_Exists";
    public const string CategoryCreate = "dbo.Category_Create";
    public const string CategoryRestore = "dbo.Category_Restore";
    public const string CategorySetActivation = "dbo.Category_SetActivation";
    public const string CategoryUpdate = "dbo.Category_Update";
    public const string CategorySoftDelete = "dbo.Category_SoftDelete";
    public const string ProductGetAvailable = "dbo.Product_GetAvailable";
    public const string ProductGetById = "dbo.Product_GetById";
    public const string ProductGetManagedByShop = "dbo.Product_GetManagedByShop";
    public const string ProductGetForManagement = "dbo.Product_GetForManagement";
    public const string ProductGetShopId = "dbo.Product_GetShopId";
    public const string ProductCreate = "dbo.Product_Create";
    public const string ProductVariantCreate = "dbo.ProductVariant_Create";
    public const string ProductVariantSkuExists = "dbo.ProductVariant_SkuExists";
    public const string ProductPriceHistoryCreate = "dbo.ProductPriceHistory_Create";
    public const string ProductUpdate = "dbo.Product_Update";
    public const string ProductSoftDelete = "dbo.Product_SoftDelete";
    public const string ProductVariantGetAll = "dbo.ProductVariant_GetAll";
    public const string ProductVariantGetForManagement = "dbo.ProductVariant_GetForManagement";
    public const string ProductVariantGetById = "dbo.ProductVariant_GetById";
    public const string ProductVariantGetProductId = "dbo.ProductVariant_GetProductId";
    public const string ProductVariantClearDefault = "dbo.ProductVariant_ClearDefault";
    public const string ProductVariantUpdate = "dbo.ProductVariant_Update";
    public const string ProductVariantSoftDelete = "dbo.ProductVariant_SoftDelete";
    public const string ProductImageGetByProduct = "dbo.ProductImage_GetByProduct";
    public const string ProductImageGetById = "dbo.ProductImage_GetById";
    public const string ProductImageCreate = "dbo.ProductImage_Create";
    public const string ProductImageUpdate = "dbo.ProductImage_Update";
    public const string ProductImageSoftDelete = "dbo.ProductImage_SoftDelete";
}
