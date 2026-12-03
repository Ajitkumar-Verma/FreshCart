CREATE PROCEDURE dbo.ProductTax_Get
    @ProductId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ProductId, HsnCode, GstRate, CAST(1 AS BIT) AS IsConfigured
    FROM dbo.ProductTaxSettings
    WHERE ProductId = @ProductId AND IsDeleted = 0;
END;
