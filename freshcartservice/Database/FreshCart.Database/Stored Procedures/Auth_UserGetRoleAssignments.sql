CREATE PROCEDURE dbo.Auth_UserGetRoleAssignments
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   userRole.UserId,
             role.Name AS RoleName
    FROM     dbo.UserRoles AS userRole
             INNER JOIN
             dbo.Users AS [user]
             ON [user].Id = userRole.UserId
                AND [user].IsDeleted = @IsDeleted
             INNER JOIN
             dbo.Roles AS role
             ON role.Id = userRole.RoleId
                AND role.IsDeleted = @IsDeleted
    WHERE    userRole.IsDeleted = @IsDeleted
    ORDER BY userRole.UserId, role.Name;
END
