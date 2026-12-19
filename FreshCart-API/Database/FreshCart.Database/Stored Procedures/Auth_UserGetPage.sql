CREATE PROCEDURE dbo.Auth_UserGetPage
(
    @Query NVARCHAR (160),
    @RoleName NVARCHAR (256) = NULL,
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
    AS (SELECT account.Id,
               account.InternalId,
               COALESCE (account.Email, N'') AS Email,
               COALESCE (account.DisplayName, N'') AS DisplayName,
               account.PhoneNumber,
               CAST (CASE WHEN account.ProfilePicture IS NULL THEN 0 ELSE 1 END AS BIT) AS HasProfilePicture,
               account.CreatedOn,
               account.UpdatedOn,
               COALESCE ((SELECT STRING_AGG(role.Name, N',') WITHIN GROUP (ORDER BY role.Name)
                          FROM   dbo.UserRoles AS assignment
                                 INNER JOIN
                                 dbo.Roles AS role
                                 ON role.Id = assignment.RoleId
                                    AND role.IsDeleted = @IsDeleted
                          WHERE  assignment.UserId = account.Id
                                 AND assignment.IsDeleted = @IsDeleted), N'') AS RoleNames
        FROM   dbo.Users AS account
        WHERE  account.IsDeleted = @IsDeleted
               AND (@Query = N''
                    OR CHARINDEX(@Query, account.DisplayName) > 0
                    OR CHARINDEX(@Query, account.Email) > 0
                    OR CHARINDEX(@Query, account.PhoneNumber) > 0)
               AND (@RoleName IS NULL
                    OR EXISTS (SELECT 1
                               FROM   dbo.UserRoles AS assignment
                                      INNER JOIN
                                      dbo.Roles AS role
                                      ON role.Id = assignment.RoleId
                                         AND role.IsDeleted = @IsDeleted
                               WHERE  assignment.UserId = account.Id
                                      AND assignment.IsDeleted = @IsDeleted
                                      AND role.Name = @RoleName)))
    SELECT   Id,
             Email,
             DisplayName,
             PhoneNumber,
             HasProfilePicture,
             CreatedOn,
             UpdatedOn,
             RoleNames,
             COUNT(*) OVER () AS TotalCount
    FROM     Matched
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'name' THEN DisplayName WHEN N'email' THEN Email WHEN N'roles' THEN RoleNames END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'name' THEN DisplayName WHEN N'email' THEN Email WHEN N'roles' THEN RoleNames END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'phone' THEN PhoneNumber END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'phone' THEN PhoneNumber END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'createdOn' THEN CreatedOn END END DESC,
             InternalId DESC
    OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY;
END
