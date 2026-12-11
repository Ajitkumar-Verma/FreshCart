CREATE VIEW dbo.ProductAlertState
AS
SELECT variant.Id AS ProductVariantId,product.Id AS ProductId,product.Name AS ProductName,
 variant.UnitName,variant.UnitQuantity,variant.UnitPrice AS CurrentPrice,variant.CurrencyCode,
 CONVERT(bit,CASE WHEN publicPack.Id IS NOT NULL AND product.IsActive=1 AND product.IsDeleted=0 AND category.IsActive=1 AND category.IsDeleted=0 AND variant.IsActive=1 AND variant.IsDeleted=0 AND shop.Status=1 AND shop.IsDeleted=0 THEN 1 ELSE 0 END) AS IsPublic,
 CONVERT(bit,CASE WHEN publicPack.Id IS NOT NULL AND product.IsActive=1 AND product.IsDeleted=0 AND category.IsActive=1 AND category.IsDeleted=0 AND variant.IsActive=1 AND variant.IsDeleted=0 AND shop.Status=1 AND shop.IsDeleted=0 AND EXISTS(
 SELECT 1 FROM dbo.Inventory stock JOIN dbo.ShopBranches branch ON branch.Id=stock.ShopBranchId
 WHERE stock.ProductVariantId=variant.Id AND stock.IsDeleted=0 AND stock.QuantityOnHand>0
 AND branch.ShopId=shop.Id AND branch.IsActive=1 AND branch.IsDeleted=0) THEN 1 ELSE 0 END) AS IsAvailable
FROM dbo.ProductVariants variant JOIN dbo.Products product ON product.Id=variant.ProductId JOIN dbo.Shops shop ON shop.Id=product.ShopId JOIN dbo.Categories category ON category.Id=product.CategoryId
OUTER APPLY(SELECT TOP(1) defaultVariant.Id FROM dbo.ProductVariants defaultVariant WHERE defaultVariant.ProductId=product.Id AND defaultVariant.IsDefault=1 AND defaultVariant.IsActive=1 AND defaultVariant.IsDeleted=0) publicPack;
