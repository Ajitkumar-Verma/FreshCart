CREATE PROCEDURE dbo.Inventory_GetPage
(
    @ShopId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
    @LowStockOnly BIT,
    @Skip INT,
    @Take INT,
    @SortBy NVARCHAR (40),
    @SortDescending BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;
    DECLARE @AllStock BIT = 0;
    DECLARE @Ascending BIT = 0;
    DECLARE @Descending BIT = 1;

    WITH Matched
    AS (SELECT inventory.Id,
               inventory.InternalId,
               inventory.ShopBranchId,
               inventory.ProductVariantId,
               branch.Name AS BranchName,
               product.Name AS ProductName,
               variant.UnitName AS VariantName,
               inventory.QuantityOnHand,
               inventory.ReorderLevel,
               CAST (CASE WHEN inventory.QuantityOnHand <= inventory.ReorderLevel THEN 1 ELSE 0 END AS BIT) AS IsLowStock
        FROM   dbo.Inventory AS inventory
               INNER JOIN
               dbo.ShopBranches AS branch
               ON branch.Id = inventory.ShopBranchId
               INNER JOIN
               dbo.ProductVariants AS variant
               ON variant.Id = inventory.ProductVariantId
               INNER JOIN
               dbo.Products AS product
               ON product.Id = variant.ProductId
        WHERE  branch.ShopId = @ShopId
               AND branch.IsDeleted = @IsDeleted
               AND inventory.IsDeleted = @IsDeleted
               AND variant.IsDeleted = @IsDeleted
               AND product.IsDeleted = @IsDeleted
               AND (@LowStockOnly = @AllStock
                    OR inventory.QuantityOnHand <= inventory.ReorderLevel)
               AND (@Query = N''
                    OR CHARINDEX(@Query, product.Name) > 0
                    OR CHARINDEX(@Query, variant.UnitName) > 0
                    OR CHARINDEX(@Query, branch.Name) > 0))
    SELECT   Id,
             ShopBranchId,
             ProductVariantId,
             ProductName,
             VariantName,
             QuantityOnHand,
             ReorderLevel,
             IsLowStock,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'product' THEN ProductName WHEN N'branch' THEN BranchName END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'product' THEN ProductName WHEN N'branch' THEN BranchName END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'onHand' THEN QuantityOnHand WHEN N'reorderLevel' THEN ReorderLevel WHEN N'status' THEN CAST (IsLowStock AS DECIMAL (18, 4)) END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'onHand' THEN QuantityOnHand WHEN N'reorderLevel' THEN ReorderLevel WHEN N'status' THEN CAST (IsLowStock AS DECIMAL (18, 4)) END END DESC,
             ProductName,
             VariantName,
             InternalId
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
