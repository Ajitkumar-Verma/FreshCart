CREATE PROCEDURE dbo.Auth_UserRoleRestore
(
    @Id UNIQUEIDENTIFIER,
    @ActorUserId UNIQUEIDENTIFIER = NULL,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    DECLARE @Deleted AS BIT = 1;
    UPDATE dbo.UserRoles
    SET    IsDeleted = @IsDeleted,
           DeletedBy = NULL,
           DeletedAt = NULL,
           UpdatedBy = COALESCE (@ActorUserId, UserId),
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND IsDeleted = @Deleted;

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END);
END
