CREATE PROCEDURE dbo.ShoppingSuggestion_Get
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    WITH     RecentCategories
    AS       (SELECT   TOP (20) product.CategoryId
              FROM     dbo.Orders AS purchase
                       INNER JOIN
                       dbo.ShopOrders AS shipment
                       ON shipment.OrderId = purchase.Id
                          AND shipment.IsDeleted = @IsDeleted
                          AND shipment.Status <> 6
                       INNER JOIN
                       dbo.OrderItems AS item
                       ON item.ShopOrderId = shipment.Id
                          AND item.IsDeleted = @IsDeleted
                       INNER JOIN
                       dbo.ProductVariants AS variant
                       ON variant.Id = item.ProductVariantId
                       INNER JOIN
                       dbo.Products AS product
                       ON product.Id = variant.ProductId
              WHERE    purchase.UserId = @UserId
                       AND purchase.IsDeleted = @IsDeleted
                       AND purchase.OrderStatus <> 6
              ORDER BY purchase.CreatedOn DESC, item.InternalId DESC)
    SELECT   TOP (8) product.Id AS ProductId,
                     variant.Id AS ProductVariantId,
                     product.Name,
                     product.ShopId,
                     shop.Name AS ShopName,
                     product.CategoryId,
                     variant.UnitName,
                     variant.UnitQuantity,
                     variant.UnitPrice AS Price,
                     variant.CurrencyCode,
                     CONVERT (BIT, CASE WHEN tax.Id IS NOT NULL THEN 1 ELSE 0 END) AS TaxConfigured,
                     COALESCE (tax.GstRate, 0) AS GstRate,
                     tax.HsnCode,
                     CONVERT (BIT, 1) AS IsAvailable,
                     CONVERT (BIT, 1) AS IsActive,
                     (SELECT   TOP (1) image.ImageUrl
                      FROM     dbo.ProductImages AS image
                      WHERE    image.ProductId = product.Id
                               AND image.IsDeleted = @IsDeleted
                      ORDER BY image.SortOrder, image.InternalId) AS ImageUrl
    FROM     dbo.Products AS product
             INNER JOIN
             dbo.Shops AS shop
             ON shop.Id = product.ShopId
             INNER JOIN
             dbo.Categories AS category
             ON category.Id = product.CategoryId
                AND category.IsActive = 1
                AND category.IsDeleted = @IsDeleted CROSS APPLY (SELECT   TOP (1) candidate.*
                                                        FROM     dbo.ProductVariants AS candidate
                                                        WHERE    candidate.ProductId = product.Id
                                                                 AND candidate.IsDefault = 1
                                                                 AND candidate.IsActive = 1
                                                                 AND candidate.IsDeleted = @IsDeleted
                                                        ORDER BY candidate.IsDefault DESC, candidate.InternalId) AS variant
             LEFT OUTER JOIN
             dbo.ProductTaxSettings AS tax
             ON tax.ProductId = product.Id
                AND tax.IsDeleted = @IsDeleted
    WHERE    product.IsActive = 1
             AND product.IsDeleted = @IsDeleted
             AND shop.Status = 1
             AND shop.IsDeleted = @IsDeleted
             AND product.CategoryId IN (SELECT CategoryId
                                        FROM   RecentCategories)
             AND EXISTS (SELECT 1
                         FROM   dbo.ShoppingPreferences
                         WHERE  UserId = @UserId
                                AND RecommendationsEnabled = 1)
             AND EXISTS (SELECT 1
                         FROM   dbo.Inventory AS stock
                                INNER JOIN
                                dbo.ShopBranches AS branch
                                ON branch.Id = stock.ShopBranchId
                         WHERE  stock.ProductVariantId = variant.Id
                                AND stock.QuantityOnHand > 0
                                AND stock.IsDeleted = @IsDeleted
                                AND branch.ShopId = shop.Id
                                AND branch.IsActive = 1
                                AND branch.IsDeleted = @IsDeleted)
    ORDER BY (SELECT COUNT(*)
              FROM   RecentCategories AS recent
              WHERE  recent.CategoryId = product.CategoryId) DESC, product.Name, product.InternalId;
END
