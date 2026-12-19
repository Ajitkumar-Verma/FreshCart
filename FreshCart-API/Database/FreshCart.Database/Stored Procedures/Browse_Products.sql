CREATE PROCEDURE dbo.Browse_Products
(
    @ShopId UNIQUEIDENTIFIER=NULL,
    @CategoryId UNIQUEIDENTIFIER=NULL,
    @Search NVARCHAR (180)=NULL,
    @MinimumPrice DECIMAL (10, 2)=NULL,
    @MaximumPrice DECIMAL (10, 2)=NULL,
    @AvailableOnly BIT=0,
    @Take INT,
    @Skip INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    DECLARE @SearchPattern AS NVARCHAR (362) = N'%' + REPLACE(REPLACE(REPLACE(REPLACE(LTRIM(RTRIM(@Search)), N'~', N'~~'), N'%', N'~%'), N'_', N'~_'), N'[', N'~[') + N'%';
    SELECT   p.Id AS ProductId,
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
    FROM     dbo.Products AS p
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
    WHERE    p.IsActive = 1
             AND p.IsDeleted = @IsDeleted
             AND (@ShopId IS NULL
                  OR p.ShopId = @ShopId)
             AND (@CategoryId IS NULL
                  OR p.CategoryId = @CategoryId)
             AND (@Search IS NULL
                  OR @Search = N''
                  OR p.Name LIKE @SearchPattern ESCAPE N'~'
                  OR p.Description LIKE @SearchPattern ESCAPE N'~'
                  OR shop.Name LIKE @SearchPattern ESCAPE N'~'
                  OR c.Name LIKE @SearchPattern ESCAPE N'~'
                  OR v.SKU LIKE @SearchPattern ESCAPE N'~')
             AND (@MinimumPrice IS NULL
                  OR v.UnitPrice >= @MinimumPrice)
             AND (@MaximumPrice IS NULL
                  OR v.UnitPrice <= @MaximumPrice)
             AND (@AvailableOnly = 0
                  OR EXISTS (SELECT 1
                             FROM   dbo.Inventory AS availability
                             WHERE  availability.ProductVariantId = v.Id
                                    AND availability.QuantityOnHand > 0
                                    AND availability.IsDeleted = @IsDeleted))
    ORDER BY p.Name, p.Id
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
