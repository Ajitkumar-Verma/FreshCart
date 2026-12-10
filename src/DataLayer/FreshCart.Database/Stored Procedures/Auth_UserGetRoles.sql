CREATE PROCEDURE dbo.Auth_UserGetRoles
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   r.Name
    FROM     dbo.UserRoles AS ur
             INNER JOIN
             dbo.Roles AS r
             ON r.Id = ur.RoleId
                AND r.IsDeleted = @IsDeleted
             INNER JOIN
             dbo.Users AS u
             ON u.Id = ur.UserId
                AND u.IsDeleted = @IsDeleted
    WHERE    ur.UserId = @UserId
             AND ur.IsDeleted = @IsDeleted
             AND r.Name IS NOT NULL
    ORDER BY r.Name;
END
