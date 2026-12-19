CREATE PROCEDURE dbo.WishlistItem_GetPage
(
    @WishlistId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
    @Skip INT,
    @Take INT,
    @SortBy NVARCHAR (40),
    @SortDescending BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;
    DECLARE @Ascending BIT = 0;
    DECLARE @Descending BIT = 1;

    WITH Matched
    AS (SELECT item.Id,
               item.InternalId,
               item.AddedAt,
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
        FROM   dbo.WishlistItems AS item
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
        WHERE  item.WishlistId = @WishlistId
               AND item.IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, product.Name) > 0))
    SELECT   Id,
             ProductVariantId,
             Quantity,
             ProductId,
             ProductName,
             ShopId,
             Price,
             CurrencyCode,
             IsAvailable,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN ProductName END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN ProductName END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'price' THEN Price END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'price' THEN Price END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'addedAt' THEN AddedAt END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'addedAt' THEN AddedAt END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
