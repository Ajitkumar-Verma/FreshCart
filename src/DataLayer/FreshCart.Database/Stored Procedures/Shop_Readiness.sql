CREATE PROCEDURE dbo.Shop_Readiness
(
    @ShopId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.Shops
                                   WHERE  Id = @ShopId
                                          AND Status = 1
                                          AND IsDeleted = @IsDeleted) THEN 1 ELSE 0 END AS BIT) AS Approved,
           CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.ShopBranches
                                   WHERE  ShopId = @ShopId
                                          AND IsActive = 1
                                          AND IsDeleted = @IsDeleted) THEN 1 ELSE 0 END AS BIT) AS HasBranch,
           CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.Products AS product
                                          INNER JOIN
                                          dbo.Categories AS category
                                          ON category.Id = product.CategoryId
                                             AND category.IsActive = 1
                                             AND category.IsDeleted = @IsDeleted
                                          INNER JOIN
                                          dbo.ProductVariants AS variant
                                          ON variant.ProductId = product.Id
                                             AND variant.IsDefault = 1
                                             AND variant.IsActive = 1
                                             AND variant.IsDeleted = @IsDeleted
                                   WHERE  product.ShopId = @ShopId
                                          AND product.IsActive = 1
                                          AND product.IsDeleted = @IsDeleted) THEN 1 ELSE 0 END AS BIT) AS HasCatalog,
           CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.Inventory AS stock
                                          INNER JOIN
                                          dbo.ShopBranches AS branch
                                          ON branch.Id = stock.ShopBranchId
                                             AND branch.IsActive = 1
                                             AND branch.IsDeleted = @IsDeleted
                                   WHERE  branch.ShopId = @ShopId
                                          AND stock.QuantityOnHand > 0
                                          AND stock.IsDeleted = @IsDeleted) THEN 1 ELSE 0 END AS BIT) AS HasStock,
           CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.ShopBranches AS branch
                                   WHERE  branch.ShopId = @ShopId
                                          AND branch.IsActive = 1
                                          AND branch.IsDeleted = @IsDeleted
                                          AND EXISTS (SELECT 1
                                                      FROM   dbo.DeliveryZones
                                                      WHERE  ShopBranchId = branch.Id
                                                             AND IsActive = 1
                                                             AND IsDeleted = @IsDeleted)
                                          AND EXISTS (SELECT 1
                                                      FROM   dbo.DeliverySlots
                                                      WHERE  ShopBranchId = branch.Id
                                                             AND IsActive = 1
                                                             AND IsDeleted = @IsDeleted)) THEN 1 ELSE 0 END AS BIT) AS HasDelivery,
           CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.Products
                                   WHERE  ShopId = @ShopId
                                          AND IsActive = 1
                                          AND IsDeleted = @IsDeleted)
                           AND NOT EXISTS (SELECT 1
                                           FROM   dbo.Products AS product
                                                  LEFT OUTER JOIN
                                                  dbo.ProductTaxSettings AS tax
                                                  ON tax.ProductId = product.Id
                                                     AND tax.IsDeleted = @IsDeleted
                                           WHERE  product.ShopId = @ShopId
                                                  AND product.IsActive = 1
                                                  AND product.IsDeleted = @IsDeleted
                                                  AND tax.ProductId IS NULL)
                           AND NOT EXISTS (SELECT 1
                                           FROM   dbo.ShopBranches AS branch
                                                  LEFT OUTER JOIN
                                                  dbo.BranchTaxSettings AS tax
                                                  ON tax.BranchId = branch.Id
                                                     AND tax.IsDeleted = @IsDeleted
                                           WHERE  branch.ShopId = @ShopId
                                                  AND branch.IsActive = 1
                                                  AND branch.IsDeleted = @IsDeleted
                                                  AND tax.BranchId IS NULL) THEN 1 ELSE 0 END AS BIT) AS HasTaxSettings;
END
