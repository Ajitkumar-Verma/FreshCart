CREATE PROCEDURE dbo.ProductVariant_GetById
(
    @VariantId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           ProductId,
           SKU,
           UnitName,
           UnitQuantity,
           UnitPrice,
           CurrencyCode,
           IsDefault,
           IsActive
    FROM   dbo.ProductVariants
    WHERE  Id = @VariantId
           AND IsDeleted = @IsDeleted;
END
