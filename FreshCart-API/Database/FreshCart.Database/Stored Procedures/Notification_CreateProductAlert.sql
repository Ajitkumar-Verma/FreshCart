CREATE PROCEDURE dbo.Notification_CreateProductAlert
(
    @Id UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @ProductId UNIQUEIDENTIFIER,
    @Title NVARCHAR (160),
    @Message NVARCHAR (1000)
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT  dbo.Notifications
    (
        Id,
        UserId,
        ProductId,
        Title,
        Message,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @UserId,
        @ProductId,
        @Title,
        @Message,
        NULL
    );
END
