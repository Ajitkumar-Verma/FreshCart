CREATE PROCEDURE dbo.OrderEmail_Create
(
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @Recipient NVARCHAR (256),
    @Title NVARCHAR (160),
    @Message NVARCHAR (1000),
    @CreatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.OrderEmails
    (
        Id,
        OrderId,
        UserId,
        Recipient,
        Title,
        Message,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @OrderId,
        @UserId,
        @Recipient,
        @Title,
        @Message,
        @CreatedBy
    );
END
