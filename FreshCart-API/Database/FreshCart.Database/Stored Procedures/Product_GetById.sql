CREATE PROCEDURE dbo.Product_GetById
(
    @ProductId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT TOP (1) p.Id AS ProductId,
                   v.Id AS ProductVariantId,
                   p.ShopId,
                   p.CategoryId,
                   p.Name,
                   p.IsActive,
                   shop.Name AS ShopName,
                   c.Name AS CategoryName,
                   (SELECT   TOP (1) image.ImageUrl
                    FROM     dbo.ProductImages AS image
                    WHERE    image.ProductId = p.Id
                             AND image.IsDeleted = @IsDeleted
                    ORDER BY image.SortOrder, image.InternalId) AS ImageUrl,
                   p.Description,
                   p.Origin,
                   p.Season,
                   p.Grade,
                   p.PackedOn,
                   p.StorageInstructions,
                   p.CertificationName,
                   p.CertificationReference,
                   v.SKU,
                   v.UnitName,
                   v.UnitQuantity,
                   v.UnitPrice AS Price,
                   v.CurrencyCode,
                   CAST (CASE WHEN tax.ProductId IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS TaxConfigured,
                   COALESCE (tax.GstRate, 0) AS GstRate,
                   tax.HsnCode,
                   CAST (CASE WHEN EXISTS (SELECT 1
                                           FROM   dbo.Inventory AS i
                                           WHERE  i.ProductVariantId = v.Id
                                                  AND i.QuantityOnHand > 0
                                                  AND i.IsDeleted = @IsDeleted) THEN 1 ELSE 0 END AS BIT) AS IsAvailable
    FROM   dbo.Products AS p
           INNER JOIN
           dbo.Shops AS shop
           ON shop.Id = p.ShopId
              AND shop.Status = 1
              AND shop.IsDeleted = @IsDeleted
           INNER JOIN
           dbo.Categories AS c
           ON c.Id = p.CategoryId
              AND c.IsActive = 1
              AND c.IsDeleted = @IsDeleted
           INNER JOIN
           dbo.ProductVariants AS v
           ON v.ProductId = p.Id
              AND v.IsDefault = 1
              AND v.IsActive = 1
              AND v.IsDeleted = @IsDeleted
           LEFT OUTER JOIN
           dbo.ProductTaxSettings AS tax
           ON tax.ProductId = p.Id
              AND tax.IsDeleted = @IsDeleted
    WHERE  p.Id = @ProductId
           AND p.IsActive = 1
           AND p.IsDeleted = @IsDeleted;
END
