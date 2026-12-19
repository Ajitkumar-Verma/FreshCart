CREATE PROCEDURE dbo.Auth_UserGetActiveRoleUserCount
(
    @RoleId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT COUNT(*)
    FROM   dbo.UserRoles AS userRole
           INNER JOIN
           dbo.Users AS [user]
           ON [user].Id = userRole.UserId
              AND [user].IsDeleted = @IsDeleted
    WHERE  userRole.RoleId = @RoleId
           AND userRole.IsDeleted = @IsDeleted;
END
