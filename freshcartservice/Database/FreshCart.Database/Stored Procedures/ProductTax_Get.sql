CREATE PROCEDURE dbo.ProductTax_Get
(
    @ProductId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT ProductId,
           HsnCode,
           GstRate,
           CAST (1 AS BIT) AS IsConfigured
    FROM   dbo.ProductTaxSettings
    WHERE  ProductId = @ProductId
           AND IsDeleted = @IsDeleted;
END
