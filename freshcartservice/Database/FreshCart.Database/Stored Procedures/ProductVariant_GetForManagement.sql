CREATE PROCEDURE dbo.ProductVariant_GetForManagement
(
    @ProductId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             ProductId,
             SKU,
             UnitName,
             UnitQuantity,
             UnitPrice,
             CurrencyCode,
             IsDefault,
             IsActive
    FROM     dbo.ProductVariants
    WHERE    ProductId = @ProductId
             AND IsDeleted = @IsDeleted
    ORDER BY IsDefault DESC, UnitQuantity;
END
