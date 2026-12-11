CREATE PROCEDURE dbo.Notification_Create
(
    @Id UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @Title NVARCHAR (160),
    @Message NVARCHAR (1000),
    @CreatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Notifications
    (
        Id,
        UserId,
        Title,
        Message,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @UserId,
        @Title,
        @Message,
        @CreatedBy
    );
END
