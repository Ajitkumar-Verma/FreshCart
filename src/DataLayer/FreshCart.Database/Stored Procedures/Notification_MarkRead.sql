CREATE PROCEDURE dbo.Notification_MarkRead
(
    @NotificationId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Notifications
    SET    ReadAt    = COALESCE (ReadAt, SYSUTCDATETIME()),
           UpdatedBy = @UserId,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @NotificationId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted;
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
