CREATE PROCEDURE dbo.Browse_Candidates
(
    @ShopId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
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
    AS (SELECT account.Id AS UserId,
               COALESCE (NULLIF (account.DisplayName, N''), account.Email, N'') AS DisplayName,
               COALESCE ((SELECT STRING_AGG(role.Name, N', ')
                          FROM   dbo.UserRoles AS assignment
                                 INNER JOIN
                                 dbo.Roles AS role
                                 ON role.Id = assignment.RoleId
                                    AND role.IsDeleted = @IsDeleted
                          WHERE  assignment.UserId = account.Id
                                 AND assignment.IsDeleted = @IsDeleted), N'') AS ApplicationRoles,
               CAST (CASE WHEN EXISTS (SELECT 1
                                       FROM   dbo.UserRoles AS assignment
                                              INNER JOIN
                                              dbo.Roles AS role
                                              ON role.Id = assignment.RoleId
                                                 AND role.IsDeleted = @IsDeleted
                                       WHERE  assignment.UserId = account.Id
                                              AND assignment.IsDeleted = @IsDeleted
                                              AND role.NormalizedName IN (N'SHOPOWNER', N'SHOPSTAFF', N'PLATFORMADMIN')) THEN 1 ELSE 0 END AS BIT) AS CanUseShopDesk,
               COALESCE (account.Email, N'') AS Email
        FROM   dbo.Users AS account
               INNER JOIN
               dbo.Shops AS shop
               ON shop.Id = @ShopId
                  AND shop.IsDeleted = @IsDeleted
        WHERE  account.IsDeleted = @IsDeleted
               AND account.Id <> shop.OwnerUserId
               AND LEN(@Query) >= 2
               AND (CHARINDEX(@Query, account.DisplayName) > 0
                    OR CHARINDEX(@Query, account.Email) > 0
                    OR account.Id = TRY_CONVERT (UNIQUEIDENTIFIER, @Query))
               AND NOT EXISTS (SELECT 1
                               FROM   dbo.ShopMemberships AS membership
                               WHERE  membership.ShopId = @ShopId
                                      AND membership.UserId = account.Id
                                      AND membership.IsDeleted = @IsDeleted))
    SELECT   UserId,
             DisplayName,
             ApplicationRoles,
             CanUseShopDesk,
             Email,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN DisplayName WHEN N'email' THEN Email END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN DisplayName WHEN N'email' THEN Email END END DESC,
             DisplayName,
             Email,
             UserId
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
