CREATE PROCEDURE dbo.WishlistItem_Create
(
    @ItemId UNIQUEIDENTIFIER,
    @WishlistId UNIQUEIDENTIFIER,
    @ProductId UNIQUEIDENTIFIER,
    @CreatedBy UNIQUEIDENTIFIER,
    @Quantity DECIMAL (10, 3)=1
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    INSERT INTO dbo.WishlistItems
    (
        Id,
        WishlistId,
        ProductId,
        ProductVariantId,
        Quantity,
        CreatedBy
    )
    SELECT @ItemId,
           @WishlistId,
           @ProductId,
           variant.Id,
           @Quantity,
           @CreatedBy
    FROM   dbo.Products AS product OUTER APPLY (SELECT   TOP (1) candidate.Id
                                                FROM     dbo.ProductVariants AS candidate
                                                WHERE    candidate.ProductId = product.Id
                                                         AND candidate.IsActive = 1
                                                         AND candidate.IsDeleted = @IsDeleted
                                                ORDER BY CASE WHEN candidate.IsDefault = 1 THEN 0 ELSE 1 END, candidate.InternalId) AS variant
    WHERE  product.Id = @ProductId;
END
