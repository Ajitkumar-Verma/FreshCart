CREATE PROCEDURE dbo.ShopMembership_GetPage
(
    @ShopId UNIQUEIDENTIFIER,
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
    AS (SELECT membership.Id,
               membership.InternalId,
               membership.ShopId,
               membership.UserId,
               membership.RoleName,
               membership.IsActive,
               COALESCE (NULLIF (account.DisplayName, N''), account.Email, N'') AS UserDisplayName,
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
               COALESCE (account.Email, N'') AS UserEmail
        FROM   dbo.ShopMemberships AS membership
               INNER JOIN
               dbo.Users AS account
               ON account.Id = membership.UserId
        WHERE  membership.ShopId = @ShopId
               AND membership.IsActive = 1
               AND membership.IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, account.DisplayName) > 0
                    OR CHARINDEX(@Query, account.Email) > 0
                    OR CHARINDEX(@Query, membership.RoleName) > 0))
    SELECT   Id,
             ShopId,
             UserId,
             RoleName,
             IsActive,
             UserDisplayName,
             ApplicationRoles,
             CanUseShopDesk,
             UserEmail,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN UserDisplayName WHEN N'email' THEN UserEmail WHEN N'role' THEN RoleName END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN UserDisplayName WHEN N'email' THEN UserEmail WHEN N'role' THEN RoleName END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'access' THEN CanUseShopDesk END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'access' THEN CanUseShopDesk END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
