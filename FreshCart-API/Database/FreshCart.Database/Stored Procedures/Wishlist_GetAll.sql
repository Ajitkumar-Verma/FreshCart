CREATE PROCEDURE dbo.Wishlist_GetAll
(
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             Name,
             ReminderOn,
             RepeatDays
    FROM     dbo.Wishlists
    WHERE    UserId = @UserId
             AND IsDeleted = @IsDeleted
    ORDER BY CreatedOn;
END
