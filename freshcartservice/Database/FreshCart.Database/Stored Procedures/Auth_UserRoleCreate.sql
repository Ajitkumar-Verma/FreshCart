CREATE PROCEDURE dbo.Auth_UserRoleCreate
(
    @Id UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @RoleId UNIQUEIDENTIFIER,
    @ActorUserId UNIQUEIDENTIFIER=NULL,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.UserRoles (Id, UserId, RoleId, CreatedBy)
    VALUES                    (@Id, @UserId, @RoleId, COALESCE (@ActorUserId, @UserId));

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END);
END
