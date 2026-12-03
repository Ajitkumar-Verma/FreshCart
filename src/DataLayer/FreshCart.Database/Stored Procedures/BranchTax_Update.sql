CREATE PROCEDURE dbo.BranchTax_Update
    @BranchId UNIQUEIDENTIFIER,
    @Gstin NVARCHAR(15),
    @DeliveryGstRate DECIMAL(5,2),
    @DeliverySacCode NVARCHAR(6),
    @UseUtgst BIT,
    @ActorUserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.BranchTaxSettings
    SET Gstin = @Gstin,
        DeliveryGstRate = @DeliveryGstRate,
        DeliverySacCode = @DeliverySacCode,
        UseUtgst = @UseUtgst,
        UpdatedBy = @ActorUserId, UpdatedOn = SYSUTCDATETIME()
    WHERE BranchId = @BranchId AND IsDeleted = 0;
    SELECT BranchId, Gstin, DeliveryGstRate, DeliverySacCode, UseUtgst, CAST(1 AS BIT) AS IsConfigured
    FROM dbo.BranchTaxSettings
    WHERE BranchId = @BranchId AND IsDeleted = 0;
END;
