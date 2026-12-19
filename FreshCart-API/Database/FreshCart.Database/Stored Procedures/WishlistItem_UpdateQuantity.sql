CREATE PROCEDURE dbo.WishlistItem_UpdateQuantity
(
    @WishlistId UNIQUEIDENTIFIER,
    @ProductId UNIQUEIDENTIFIER,
    @Quantity DECIMAL (10, 3),
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE item
    SET    Quantity  = @Quantity,
           UpdatedBy = @UpdatedBy,
           UpdatedOn = SYSUTCDATETIME()
    FROM   dbo.WishlistItems AS item
           INNER JOIN
           dbo.Wishlists AS list
           ON list.Id = item.WishlistId
    WHERE  item.WishlistId = @WishlistId
           AND item.ProductId = @ProductId
           AND list.UserId = @UpdatedBy
           AND item.IsDeleted = @IsDeleted
           AND list.IsDeleted = @IsDeleted;

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END);
END
