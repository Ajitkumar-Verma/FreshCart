CREATE PROCEDURE dbo.Notification_GetById
(
    @NotificationId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IsDeleted AS BIT = 0;
    SELECT Id,
           Title,
           Message,
           ReadAt,
           CreatedOn,
           ProductId
    FROM   dbo.Notifications
    WHERE  Id = @NotificationId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted;
END
