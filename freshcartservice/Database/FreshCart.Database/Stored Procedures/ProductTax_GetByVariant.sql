CREATE PROCEDURE dbo.ProductTax_GetByVariant
(
    @VariantId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT tax.ProductId,
           tax.HsnCode,
           tax.GstRate,
           CAST (1 AS BIT) AS IsConfigured
    FROM   dbo.ProductVariants AS variant
           INNER JOIN
           dbo.ProductTaxSettings AS tax
           ON tax.ProductId = variant.ProductId
              AND tax.IsDeleted = @IsDeleted
    WHERE  variant.Id = @VariantId
           AND variant.IsDeleted = @IsDeleted;
END
