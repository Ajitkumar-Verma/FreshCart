CREATE PROCEDURE dbo.ProductVariant_SkuExists
(
    @Sku NVARCHAR (80),
    @ExceptVariantId UNIQUEIDENTIFIER=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.ProductVariants
                                   WHERE  SKU = @Sku
                                          AND (@ExceptVariantId IS NULL
                                               OR Id <> @ExceptVariantId)) THEN 1 ELSE 0 END AS BIT);
END
