CREATE PROCEDURE dbo.Wishlist_SetReminder
(
    @WishlistId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @ReminderOn DATE=NULL,
    @RepeatDays INT=NULL,
    @ExpectedReminderOn DATE=NULL,
    @RequireExpected BIT=0
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Wishlists
    SET    ReminderOn = @ReminderOn,
           RepeatDays = @RepeatDays,
           UpdatedBy  = @UserId,
           UpdatedOn  = SYSUTCDATETIME()
    WHERE  Id = @WishlistId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted
           AND (@RequireExpected = 0
                OR (ReminderOn = @ExpectedReminderOn
                    AND (RepeatDays = @RepeatDays
                         OR (RepeatDays IS NULL
                             AND @RepeatDays IS NULL))));
END
