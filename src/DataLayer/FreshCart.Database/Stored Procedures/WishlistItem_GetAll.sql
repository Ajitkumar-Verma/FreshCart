CREATE PROCEDURE dbo.WishlistItem_GetAll
    @WishlistId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        item.Id,
        COALESCE(item.ProductVariantId,variant.Id) AS ProductVariantId,
        item.Quantity,
        product.Id AS ProductId,
        product.Name AS ProductName,
        product.ShopId,
        variant.UnitPrice AS Price,
        variant.CurrencyCode,
        CONVERT(bit,CASE WHEN product.IsActive=1 AND product.IsDeleted=0 AND shop.Status=1 AND shop.IsDeleted=0
          AND variant.IsActive=1 AND variant.IsDeleted=0 AND EXISTS(
            SELECT 1 FROM dbo.Inventory stock JOIN dbo.ShopBranches branch ON branch.Id=stock.ShopBranchId
            WHERE stock.ProductVariantId=variant.Id AND stock.IsDeleted=0 AND stock.QuantityOnHand>=item.Quantity
              AND branch.ShopId=shop.Id AND branch.IsActive=1 AND branch.IsDeleted=0
          ) THEN 1 ELSE 0 END) AS IsAvailable
    FROM dbo.WishlistItems AS item
    INNER JOIN dbo.Products AS product
        ON product.Id = item.ProductId
    INNER JOIN dbo.Shops AS shop
        ON shop.Id = product.ShopId
    OUTER APPLY
    (
        SELECT TOP (1) candidate.Id, candidate.UnitPrice, candidate.CurrencyCode,candidate.IsActive,candidate.IsDeleted
        FROM dbo.ProductVariants AS candidate
        WHERE candidate.ProductId = product.Id
          AND (candidate.Id=item.ProductVariantId OR item.ProductVariantId IS NULL)
        ORDER BY CASE WHEN candidate.Id = item.ProductVariantId THEN 0
                      WHEN candidate.IsDefault = 1 AND candidate.IsActive=1 AND candidate.IsDeleted=0 THEN 1
                      WHEN candidate.IsActive=1 AND candidate.IsDeleted=0 THEN 2 ELSE 3 END,
                 candidate.InternalId
    ) AS variant
    WHERE item.WishlistId = @WishlistId
      AND item.IsDeleted = 0
    ORDER BY item.AddedAt DESC;
END;
