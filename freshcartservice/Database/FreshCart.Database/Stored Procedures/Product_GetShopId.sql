CREATE PROCEDURE dbo.Product_GetShopId
(
    @ProductId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT ShopId
    FROM   dbo.Products
    WHERE  Id = @ProductId
           AND IsDeleted = @IsDeleted;
END
