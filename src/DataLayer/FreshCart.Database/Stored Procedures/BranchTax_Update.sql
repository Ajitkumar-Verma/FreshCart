CREATE PROCEDURE dbo.BranchTax_Update
(
    @BranchId UNIQUEIDENTIFIER,
    @Gstin NVARCHAR (15),
    @DeliveryGstRate DECIMAL (5, 2),
    @DeliverySacCode NVARCHAR (6),
    @UseUtgst BIT,
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.BranchTaxSettings
    SET    Gstin           = @Gstin,
           DeliveryGstRate = @DeliveryGstRate,
           DeliverySacCode = @DeliverySacCode,
           UseUtgst        = @UseUtgst,
           UpdatedBy       = @ActorUserId,
           UpdatedOn       = SYSUTCDATETIME()
    WHERE  BranchId = @BranchId
           AND IsDeleted = @IsDeleted;
END;
