CREATE PROCEDURE dbo.WishlistItem_GetAll
(
    @WishlistId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   item.Id,
             COALESCE (item.ProductVariantId, variant.Id) AS ProductVariantId,
             item.Quantity,
             product.Id AS ProductId,
             product.Name AS ProductName,
             product.ShopId,
             variant.UnitPrice AS Price,
             variant.CurrencyCode,
             CONVERT (BIT, CASE WHEN product.IsActive = 1
                                     AND product.IsDeleted = @IsDeleted
                                     AND shop.Status = 1
                                     AND shop.IsDeleted = @IsDeleted
                                     AND variant.IsActive = 1
                                     AND variant.IsDeleted = @IsDeleted
                                     AND EXISTS (SELECT 1
                                                 FROM   dbo.Inventory AS stock
                                                        INNER JOIN
                                                        dbo.ShopBranches AS branch
                                                        ON branch.Id = stock.ShopBranchId
                                                 WHERE  stock.ProductVariantId = variant.Id
                                                        AND stock.IsDeleted = @IsDeleted
                                                        AND stock.QuantityOnHand >= item.Quantity
                                                        AND branch.ShopId = shop.Id
                                                        AND branch.IsActive = 1
                                                        AND branch.IsDeleted = @IsDeleted) THEN 1 ELSE 0 END) AS IsAvailable
    FROM     dbo.WishlistItems AS item
             INNER JOIN
             dbo.Products AS product
             ON product.Id = item.ProductId
             INNER JOIN
             dbo.Shops AS shop
             ON shop.Id = product.ShopId OUTER APPLY (SELECT   TOP (1) candidate.Id,
                                                                       candidate.UnitPrice,
                                                                       candidate.CurrencyCode,
                                                                       candidate.IsActive,
                                                                       candidate.IsDeleted
                                                      FROM     dbo.ProductVariants AS candidate
                                                      WHERE    candidate.ProductId = product.Id
                                                               AND (candidate.Id = item.ProductVariantId
                                                                    OR item.ProductVariantId IS NULL)
                                                      ORDER BY CASE WHEN candidate.Id = item.ProductVariantId THEN 0 WHEN candidate.IsDefault = 1
                                                                                                                          AND candidate.IsActive = 1
                                                                                                                          AND candidate.IsDeleted = @IsDeleted THEN 1 WHEN candidate.IsActive = 1
                                                                                                                                                                  AND candidate.IsDeleted = @IsDeleted THEN 2 ELSE 3 END, candidate.InternalId) AS variant
    WHERE    item.WishlistId = @WishlistId
             AND item.IsDeleted = @IsDeleted
    ORDER BY item.AddedAt DESC;
END
