CREATE PROCEDURE dbo.Notification_SoftDelete
(
    @NotificationId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Notifications
    SET    IsDeleted = 1,
           DeletedBy = @UserId,
           DeletedAt = SYSUTCDATETIME(),
           UpdatedBy = @UserId,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @NotificationId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted;
    SELECT CAST (CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END
