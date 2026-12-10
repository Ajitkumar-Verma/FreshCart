CREATE PROCEDURE dbo.ShoppingSuggestion_Get @UserId UNIQUEIDENTIFIER
AS
BEGIN
 SET NOCOUNT ON;
 WITH RecentCategories AS (
 SELECT TOP(20) product.CategoryId
 FROM dbo.Orders purchase JOIN dbo.ShopOrders shipment ON shipment.OrderId=purchase.Id AND shipment.IsDeleted=0 AND shipment.Status<>6
 JOIN dbo.OrderItems item ON item.ShopOrderId=shipment.Id AND item.IsDeleted=0
 JOIN dbo.ProductVariants variant ON variant.Id=item.ProductVariantId
 JOIN dbo.Products product ON product.Id=variant.ProductId
 WHERE purchase.UserId=@UserId AND purchase.IsDeleted=0 AND purchase.OrderStatus<>6
 ORDER BY purchase.CreatedOn DESC,item.InternalId DESC
 )
 SELECT TOP(8) product.Id AS ProductId,variant.Id AS ProductVariantId,product.Name,product.ShopId,shop.Name AS ShopName,
 product.CategoryId,variant.UnitName,variant.UnitQuantity,variant.UnitPrice AS Price,variant.CurrencyCode,
 CONVERT(bit,CASE WHEN tax.Id IS NOT NULL THEN 1 ELSE 0 END) AS TaxConfigured,COALESCE(tax.GstRate,0) AS GstRate,tax.HsnCode,
 CONVERT(bit,1) AS IsAvailable,CONVERT(bit,1) AS IsActive,
 (SELECT TOP(1) image.ImageUrl FROM dbo.ProductImages image WHERE image.ProductId=product.Id AND image.IsDeleted=0 ORDER BY image.SortOrder,image.InternalId) AS ImageUrl
 FROM dbo.Products product JOIN dbo.Shops shop ON shop.Id=product.ShopId
 JOIN dbo.Categories category ON category.Id=product.CategoryId AND category.IsActive=1 AND category.IsDeleted=0
 CROSS APPLY (SELECT TOP(1) candidate.* FROM dbo.ProductVariants candidate
 WHERE candidate.ProductId=product.Id AND candidate.IsDefault=1 AND candidate.IsActive=1 AND candidate.IsDeleted=0
 ORDER BY candidate.IsDefault DESC,candidate.InternalId) variant
 LEFT JOIN dbo.ProductTaxSettings tax ON tax.ProductId=product.Id AND tax.IsDeleted=0
 WHERE product.IsActive=1 AND product.IsDeleted=0 AND shop.Status=1 AND shop.IsDeleted=0
 AND product.CategoryId IN(SELECT CategoryId FROM RecentCategories)
 AND EXISTS(SELECT 1 FROM dbo.ShoppingPreferences WHERE UserId=@UserId AND RecommendationsEnabled=1)
 AND EXISTS(SELECT 1 FROM dbo.Inventory stock JOIN dbo.ShopBranches branch ON branch.Id=stock.ShopBranchId
 WHERE stock.ProductVariantId=variant.Id AND stock.QuantityOnHand>0 AND stock.IsDeleted=0 AND branch.ShopId=shop.Id AND branch.IsActive=1 AND branch.IsDeleted=0)
 ORDER BY (SELECT COUNT(*) FROM RecentCategories recent WHERE recent.CategoryId=product.CategoryId) DESC,product.Name,product.InternalId;
END;
