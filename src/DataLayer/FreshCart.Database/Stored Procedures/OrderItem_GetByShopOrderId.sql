CREATE PROCEDURE dbo.OrderItem_GetByShopOrderId
    @ShopOrderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT item.Id,
           item.ProductVariantId,
           CASE WHEN product.IsDeleted = 0 AND product.IsActive = 1 AND variant.IsDeleted = 0
                THEN product.Id END AS ProductId,
           (SELECT TOP (1) image.ImageUrl
            FROM dbo.ProductImages AS image
            WHERE image.ProductId = product.Id AND image.IsDeleted = 0
            ORDER BY image.SortOrder, image.InternalId) AS ImageUrl,
           item.ProductName,
           item.UnitName,
           item.Origin, item.Season, item.Grade, item.PackedOn,
           item.StorageInstructions, item.CertificationName, item.CertificationReference,
           item.Quantity,
           item.UnitPrice,
           item.LineTotal,
           item.SubstitutionPreference,
           item.MaximumSubstituteUnitPrice
    FROM dbo.OrderItems AS item
    LEFT JOIN dbo.ProductVariants AS variant ON variant.Id = item.ProductVariantId
    LEFT JOIN dbo.Products AS product ON product.Id = variant.ProductId
    WHERE item.ShopOrderId = @ShopOrderId
      AND item.IsDeleted = 0
    ORDER BY item.CreatedOn, item.InternalId;
END;
