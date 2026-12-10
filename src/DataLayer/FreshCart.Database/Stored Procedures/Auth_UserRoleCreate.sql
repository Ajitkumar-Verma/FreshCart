CREATE PROCEDURE dbo.Auth_UserRoleCreate
(
    @UserId UNIQUEIDENTIFIER,
    @RoleId UNIQUEIDENTIFIER,
    @ActorUserId UNIQUEIDENTIFIER=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    MERGE INTO dbo.UserRoles WITH (HOLDLOCK)
     AS target
    USING (SELECT @UserId AS UserId,
                  @RoleId AS RoleId) AS source ON target.UserId = source.UserId
                                                  AND target.RoleId = source.RoleId
    WHEN MATCHED AND target.IsDeleted = 1 THEN UPDATE
    SET IsDeleted = @IsDeleted,
        DeletedBy = NULL,
        DeletedAt = NULL,
        UpdatedBy = COALESCE (@ActorUserId, @UserId),
        UpdatedOn = SYSUTCDATETIME()
    WHEN NOT MATCHED THEN INSERT (UserId, RoleId, CreatedBy) VALUES
    (source.UserId, source.RoleId, COALESCE (@ActorUserId, @UserId));
END
