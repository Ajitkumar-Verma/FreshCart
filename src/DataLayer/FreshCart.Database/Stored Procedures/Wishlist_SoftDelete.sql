CREATE PROCEDURE dbo.Wishlist_SoftDelete
(
    @UserId UNIQUEIDENTIFIER,
    @WishlistId UNIQUEIDENTIFIER,
    @DeletedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Wishlists
    SET    IsDeleted = 1,
           DeletedBy = @DeletedBy,
           DeletedAt = SYSUTCDATETIME(),
           UpdatedBy = @DeletedBy,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @WishlistId
           AND UserId = @UserId
           AND IsDeleted = @IsDeleted;
    SELECT CAST (CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END
