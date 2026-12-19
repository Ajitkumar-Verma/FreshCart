CREATE PROCEDURE dbo.Wishlist_Update
(
    @UserId UNIQUEIDENTIFIER,
    @WishlistId UNIQUEIDENTIFIER,
    @Name NVARCHAR (100),
    @UpdatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Wishlists
    SET    Name      = @Name,
           UpdatedBy = @UpdatedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @WishlistId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted;
END
