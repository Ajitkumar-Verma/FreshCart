CREATE PROCEDURE dbo.Shop_GetManagedPage
(
    @UserId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
    @Status TINYINT = NULL,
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
    AS (SELECT shop.Id,
               shop.InternalId,
               shop.Name,
               shop.Slug,
               shop.Description,
               shop.OwnerUserId,
               shop.Status,
               shop.PlatformFeePercent
        FROM   dbo.Shops AS shop
        WHERE  shop.IsDeleted = @IsDeleted
               AND (shop.OwnerUserId = @UserId
                    OR EXISTS (SELECT 1
                               FROM   dbo.ShopMemberships AS membership
                               WHERE  membership.ShopId = shop.Id
                                      AND membership.UserId = @UserId
                                      AND membership.IsActive = 1
                                      AND membership.IsDeleted = @IsDeleted)
                    OR EXISTS (SELECT 1
                               FROM   dbo.UserRoles AS userRole
                                      INNER JOIN
                                      dbo.Roles AS role
                                      ON role.Id = userRole.RoleId
                               WHERE  userRole.UserId = @UserId
                                      AND userRole.IsDeleted = @IsDeleted
                                      AND role.NormalizedName = N'PLATFORMADMIN'
                                      AND role.IsDeleted = @IsDeleted))
               AND (@Query = N''
                    OR CHARINDEX(@Query, shop.Name) > 0
                    OR CHARINDEX(@Query, shop.Slug) > 0)
               AND (@Status IS NULL
                    OR shop.Status = @Status))
    SELECT   Id,
             Name,
             Slug,
             Description,
             OwnerUserId,
             Status,
             PlatformFeePercent,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN Name WHEN N'slug' THEN Slug END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN Name WHEN N'slug' THEN Slug END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'status' THEN Status END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'status' THEN Status END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
