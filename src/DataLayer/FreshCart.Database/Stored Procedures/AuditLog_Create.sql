CREATE PROCEDURE dbo.AuditLog_Create
(
    @ActorUserId UNIQUEIDENTIFIER,
    @Action NVARCHAR (120),
    @EntityName NVARCHAR (120),
    @EntityId NVARCHAR (100),
    @Details NVARCHAR (MAX),
    @CreatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.AuditLogs
    (
        ActorUserId,
        Action,
        EntityName,
        EntityId,
        Details,
        CreatedBy
    )
    VALUES
    (
        @ActorUserId,
        @Action,
        @EntityName,
        @EntityId,
        @Details,
        @CreatedBy
    );
END
