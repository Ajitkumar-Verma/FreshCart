CREATE PROCEDURE dbo.ProductTax_Update
    @ProductId UNIQUEIDENTIFIER,
    @HsnCode NVARCHAR(8),
    @GstRate DECIMAL(5,2),
    @ActorUserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ProductTaxSettings
    SET HsnCode = @HsnCode,
        GstRate = @GstRate,
        UpdatedBy = @ActorUserId, UpdatedOn = SYSUTCDATETIME()
    WHERE ProductId = @ProductId AND IsDeleted = 0;
    SELECT ProductId, HsnCode, GstRate, CAST(1 AS BIT) AS IsConfigured
    FROM dbo.ProductTaxSettings
    WHERE ProductId = @ProductId AND IsDeleted = 0;
END;
