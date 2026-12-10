CREATE PROCEDURE dbo.ProductVariant_ClearDefault
(
    @ProductId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.ProductVariants
    SET    IsDefault = 0
    WHERE  ProductId = @ProductId
           AND IsDefault = 1
           AND IsDeleted = @IsDeleted;
END
