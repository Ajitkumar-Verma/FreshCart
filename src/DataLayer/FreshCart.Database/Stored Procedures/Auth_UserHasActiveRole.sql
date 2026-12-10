CREATE PROCEDURE dbo.Auth_UserHasActiveRole
(
    @RoleId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.UserRoles AS UserRole
                                          INNER JOIN
                                          dbo.Users AS [User]
                                          ON [User].Id = UserRole.UserId
                                   WHERE  UserRole.RoleId = @RoleId
                                          AND UserRole.IsDeleted = @IsDeleted
                                          AND [User].IsDeleted = @IsDeleted) THEN 1 ELSE 0 END AS BIT) AS HasActiveUser;
END
