CREATE PROCEDURE dbo.Product_GetManagedPage
(
    @ActorUserId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
    @ShopId UNIQUEIDENTIFIER = NULL,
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
    AS (SELECT product.Id AS ProductId,
               product.InternalId,
               variant.Id AS ProductVariantId,
               product.Name,
               shop.Name AS ShopName,
               category.Name AS CategoryName,
               variant.UnitPrice AS Price,
               product.CreatedOn
        FROM   dbo.Products AS product
               INNER JOIN
               dbo.Shops AS shop
               ON shop.Id = product.ShopId
                  AND shop.IsDeleted = @IsDeleted
               INNER JOIN
               dbo.Categories AS category
               ON category.Id = product.CategoryId
               INNER JOIN
               dbo.ProductVariants AS variant
               ON variant.ProductId = product.Id
                  AND variant.IsDefault = 1
                  AND variant.IsDeleted = @IsDeleted
        WHERE  product.IsDeleted = @IsDeleted
               AND (@ShopId IS NULL
                    OR product.ShopId = @ShopId)
               AND (shop.OwnerUserId = @ActorUserId
                    OR EXISTS (SELECT 1
                               FROM   dbo.ShopMemberships AS membership
                               WHERE  membership.ShopId = shop.Id
                                      AND membership.UserId = @ActorUserId
                                      AND membership.IsActive = 1
                                      AND membership.IsDeleted = @IsDeleted)
                    OR EXISTS (SELECT 1
                               FROM   dbo.UserRoles AS userRole
                                      INNER JOIN
                                      dbo.Roles AS role
                                      ON role.Id = userRole.RoleId
                               WHERE  userRole.UserId = @ActorUserId
                                      AND userRole.IsDeleted = @IsDeleted
                                      AND role.NormalizedName = N'PLATFORMADMIN'
                                      AND role.IsDeleted = @IsDeleted))
               AND (@Query = N''
                    OR CHARINDEX(@Query, product.Name) > 0
                    OR CHARINDEX(@Query, shop.Name) > 0
                    OR CHARINDEX(@Query, category.Name) > 0
                    OR CHARINDEX(@Query, variant.SKU) > 0)),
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
                 InternalId DESC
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
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN page.Name WHEN N'shop' THEN page.ShopName WHEN N'category' THEN page.CategoryName END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN page.Name WHEN N'shop' THEN page.ShopName WHEN N'category' THEN page.CategoryName END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'price' THEN page.Price END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'price' THEN page.Price END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN page.CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN page.CreatedOn END END DESC,
             page.InternalId DESC;
END
