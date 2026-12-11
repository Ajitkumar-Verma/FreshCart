CREATE PROCEDURE dbo.Wishlist_GetById
(
    @UserId UNIQUEIDENTIFIER,
    @WishlistId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           Name,
           ReminderOn,
           RepeatDays
    FROM   dbo.Wishlists
    WHERE  Id = @WishlistId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted;
END
