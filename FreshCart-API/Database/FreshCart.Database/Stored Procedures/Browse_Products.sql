CREATE PROCEDURE dbo.Browse_Products
(
    @ShopId UNIQUEIDENTIFIER=NULL,
    @CategoryId UNIQUEIDENTIFIER=NULL,
    @Query NVARCHAR (180)=NULL,
    @MinimumPrice DECIMAL (10, 2)=NULL,
    @MaximumPrice DECIMAL (10, 2)=NULL,
    @AvailableOnly BIT=0,
    @Take INT,
    @Skip INT,
    @SortBy NVARCHAR (40)=N'name',
    @SortDescending BIT=0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;
    DECLARE @Ascending BIT = 0;
    DECLARE @Descending BIT = 1;

    WITH Matched
    AS (SELECT p.Id AS ProductId,
               p.InternalId,
               v.Id AS ProductVariantId,
               p.Name,
               shop.Name AS ShopName,
               c.Name AS CategoryName,
               v.UnitPrice AS Price,
               p.CreatedOn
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
        WHERE  p.IsActive = 1
               AND p.IsDeleted = @IsDeleted
               AND (@ShopId IS NULL
                    OR p.ShopId = @ShopId)
               AND (@CategoryId IS NULL
                    OR p.CategoryId = @CategoryId)
               AND (@Query IS NULL
                    OR @Query = N''
                    OR CHARINDEX(@Query, p.Name) > 0
                    OR CHARINDEX(@Query, p.Description) > 0
                    OR CHARINDEX(@Query, shop.Name) > 0
                    OR CHARINDEX(@Query, c.Name) > 0
                    OR CHARINDEX(@Query, v.SKU) > 0)
               AND (@MinimumPrice IS NULL
                    OR v.UnitPrice >= @MinimumPrice)
               AND (@MaximumPrice IS NULL
                    OR v.UnitPrice <= @MaximumPrice)
               AND (@AvailableOnly = 0
                    OR EXISTS (SELECT 1
                               FROM   dbo.Inventory AS availability
                               WHERE  availability.ProductVariantId = v.Id
                                      AND availability.QuantityOnHand > 0
                                      AND availability.IsDeleted = @IsDeleted))),
    Paged
    AS (SELECT ProductId,
               InternalId,
               ProductVariantId,
               Name,
               ShopName,
               CategoryName,
               Price,
               CreatedOn,
               COUNT(*) OVER () AS TotalCount
        FROM   Matched
        ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN Name WHEN N'shop' THEN ShopName WHEN N'category' THEN CategoryName END END ASC,
                 CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN Name WHEN N'shop' THEN ShopName WHEN N'category' THEN CategoryName END END DESC,
                 CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'price' THEN Price END END ASC,
                 CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'price' THEN Price END END DESC,
                 CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
                 CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
                 InternalId
        OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY)
    SELECT   page.ProductId,
             page.ProductVariantId,
             product.ShopId,
             product.CategoryId,
             page.Name,
             product.IsActive,
             page.ShopName,
             page.CategoryName,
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
             page.Price,
             variant.CurrencyCode,
             CAST (CASE WHEN tax.ProductId IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS TaxConfigured,
             COALESCE (tax.GstRate, 0) AS GstRate,
             tax.HsnCode,
             CAST (CASE WHEN EXISTS (SELECT 1
                                     FROM   dbo.Inventory AS inventory
                                     WHERE  inventory.ProductVariantId = variant.Id
                                            AND inventory.QuantityOnHand > 0
                                            AND inventory.IsDeleted = @IsDeleted) THEN 1 ELSE 0 END AS BIT) AS IsAvailable,
             page.TotalCount
    FROM     Paged AS page
             INNER JOIN
             dbo.Products AS product
             ON product.Id = page.ProductId
             INNER JOIN
             dbo.ProductVariants AS variant
             ON variant.Id = page.ProductVariantId
             LEFT OUTER JOIN
             dbo.ProductTaxSettings AS tax
             ON tax.ProductId = product.Id
                AND tax.IsDeleted = @IsDeleted
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN page.Name WHEN N'shop' THEN page.ShopName WHEN N'category' THEN page.CategoryName END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN page.Name WHEN N'shop' THEN page.ShopName WHEN N'category' THEN page.CategoryName END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'price' THEN page.Price END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'price' THEN page.Price END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN page.CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN page.CreatedOn END END DESC,
             page.InternalId;
END
