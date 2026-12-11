CREATE PROCEDURE dbo.Notification_GetByUser
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             Title,
             Message,
             ReadAt,
             CreatedOn,
             ProductId
    FROM     dbo.Notifications
    WHERE    UserId = @UserId
             AND IsDeleted = @IsDeleted
    ORDER BY CreatedOn DESC;
END
