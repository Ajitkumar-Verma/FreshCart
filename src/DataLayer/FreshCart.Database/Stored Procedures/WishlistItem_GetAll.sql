CREATE PROCEDURE dbo.WishlistItem_GetAll
    @WishlistId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        item.Id,
        item.ProductVariantId,
        item.Quantity,
        product.Id AS ProductId,
        product.Name AS ProductName,
        product.ShopId,
        variant.UnitPrice AS Price,
        variant.CurrencyCode
    FROM dbo.WishlistItems AS item
    INNER JOIN dbo.Products AS product
        ON product.Id = item.ProductId
       AND product.IsActive = 1
       AND product.IsDeleted = 0
    INNER JOIN dbo.Shops AS shop
        ON shop.Id = product.ShopId
       AND shop.Status = 1
       AND shop.IsDeleted = 0
    CROSS APPLY
    (
        SELECT TOP (1) candidate.Id, candidate.UnitPrice, candidate.CurrencyCode
        FROM dbo.ProductVariants AS candidate
        WHERE candidate.ProductId = product.Id
          AND candidate.IsActive = 1
          AND candidate.IsDeleted = 0
        ORDER BY CASE WHEN candidate.Id = item.ProductVariantId THEN 0
                      WHEN candidate.IsDefault = 1 THEN 1 ELSE 2 END,
                 candidate.InternalId
    ) AS variant
    WHERE item.WishlistId = @WishlistId
      AND item.IsDeleted = 0
    ORDER BY item.AddedAt DESC;
END;
