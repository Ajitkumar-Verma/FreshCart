CREATE PROCEDURE dbo.Product_GetForManagement
(
    @ProductId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT TOP (1) product.Id AS ProductId,
                   variant.Id AS ProductVariantId,
                   product.ShopId,
                   product.CategoryId,
                   product.Name,
                   product.IsActive,
                   shop.Name AS ShopName,
                   category.Name AS CategoryName,
                   (SELECT   TOP (1) image.ImageUrl
                    FROM     dbo.ProductImages AS image
                    WHERE    image.ProductId = product.Id
                             AND image.IsDeleted = @IsDeleted
                    ORDER BY image.SortOrder, image.InternalId) AS ImageUrl,
                   product.Description,
                   product.Origin,
                   product.Season,
                   product.Grade,
                   product.PackedOn,
                   product.StorageInstructions,
                   product.CertificationName,
                   product.CertificationReference,
                   variant.SKU,
                   variant.UnitName,
                   variant.UnitQuantity,
                   variant.UnitPrice AS Price,
                   variant.CurrencyCode,
                   CAST (CASE WHEN EXISTS (SELECT 1
                                           FROM   dbo.Inventory AS inventory
                                           WHERE  inventory.ProductVariantId = variant.Id
                                                  AND inventory.QuantityOnHand > 0
                                                  AND inventory.IsDeleted = @IsDeleted) THEN 1 ELSE 0 END AS BIT) AS IsAvailable
    FROM   dbo.Products AS product
           INNER JOIN
           dbo.Shops AS shop
           ON shop.Id = product.ShopId
           INNER JOIN
           dbo.Categories AS category
           ON category.Id = product.CategoryId
           INNER JOIN
           dbo.ProductVariants AS variant
           ON variant.ProductId = product.Id
              AND variant.IsDefault = 1
              AND variant.IsDeleted = @IsDeleted
    WHERE  product.Id = @ProductId
           AND product.IsDeleted = @IsDeleted;
END
