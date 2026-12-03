CREATE PROCEDURE dbo.BranchTax_Create
    @BranchId UNIQUEIDENTIFIER,
    @Gstin NVARCHAR(15),
    @DeliveryGstRate DECIMAL(5,2),
    @DeliverySacCode NVARCHAR(6),
    @UseUtgst BIT,
    @ActorUserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.BranchTaxSettings (BranchId, Gstin, DeliveryGstRate, DeliverySacCode, UseUtgst, CreatedBy)
    VALUES (@BranchId, @Gstin, @DeliveryGstRate, @DeliverySacCode, @UseUtgst, @ActorUserId);
    SELECT BranchId, Gstin, DeliveryGstRate, DeliverySacCode, UseUtgst, CAST(1 AS BIT) AS IsConfigured
    FROM dbo.BranchTaxSettings
    WHERE BranchId = @BranchId AND IsDeleted = 0;
END;
