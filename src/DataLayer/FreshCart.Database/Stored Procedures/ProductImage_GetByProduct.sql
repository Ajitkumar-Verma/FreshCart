CREATE PROCEDURE dbo.ProductImage_GetByProduct
(
    @ProductId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             ProductId,
             ImageUrl,
             AltText,
             SortOrder
    FROM     dbo.ProductImages
    WHERE    ProductId = @ProductId
             AND IsDeleted = @IsDeleted
    ORDER BY SortOrder, CreatedOn;
END
