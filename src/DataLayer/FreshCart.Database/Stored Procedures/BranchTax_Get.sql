CREATE PROCEDURE dbo.BranchTax_Get
    @BranchId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT BranchId, Gstin, DeliveryGstRate, DeliverySacCode, UseUtgst, CAST(1 AS BIT) AS IsConfigured
    FROM dbo.BranchTaxSettings
    WHERE BranchId = @BranchId AND IsDeleted = 0;
END;
