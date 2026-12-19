CREATE PROCEDURE dbo.ProductVariant_GetProductId
(
    @VariantId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT ProductId
    FROM   dbo.ProductVariants
    WHERE  Id = @VariantId
           AND IsDeleted = @IsDeleted;
END
