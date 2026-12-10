CREATE PROCEDURE dbo.WishlistItem_UpdateQuantity
    @WishlistId UNIQUEIDENTIFIER,
    @ProductId UNIQUEIDENTIFIER,
    @Quantity DECIMAL(10,3),
    @UpdatedBy UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE item
    SET Quantity = @Quantity,
        ProductVariantId = COALESCE(
            (SELECT TOP (1) variant.Id
             FROM dbo.ProductVariants AS variant
             WHERE variant.ProductId = item.ProductId
               AND variant.IsActive = 1
               AND variant.IsDeleted = 0
             ORDER BY CASE WHEN variant.Id = item.ProductVariantId THEN 0
                           WHEN variant.IsDefault = 1 THEN 1 ELSE 2 END,
                      variant.InternalId),
            item.ProductVariantId),
        UpdatedBy = @UpdatedBy,
        UpdatedOn = SYSUTCDATETIME()
    FROM dbo.WishlistItems AS item
    INNER JOIN dbo.Wishlists AS list ON list.Id = item.WishlistId
    WHERE item.WishlistId = @WishlistId
      AND item.ProductId = @ProductId
      AND list.UserId = @UpdatedBy
      AND item.IsDeleted = 0
      AND list.IsDeleted = 0;

    SELECT CONVERT(bit, CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END);
END;
