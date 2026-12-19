CREATE PROCEDURE dbo.Notification_SoftDelete
(
    @NotificationId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.Notifications
    SET    IsDeleted = 1,
           DeletedBy = @UserId,
           DeletedAt = SYSUTCDATETIME(),
           UpdatedBy = @UserId,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @NotificationId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted;
    SET @Succeeded = CAST (CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END
