CREATE PROCEDURE dbo.Auth_UserRoleGet
(
    @UserId UNIQUEIDENTIFIER,
    @RoleId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id,
           UserId,
           RoleId,
           IsDeleted
    FROM   dbo.UserRoles WITH (UPDLOCK, HOLDLOCK)
    WHERE  UserId = @UserId
           AND RoleId = @RoleId;
END
