CREATE PROCEDURE dbo.BranchTax_Get
(
    @BranchId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT BranchId,
           Gstin,
           DeliveryGstRate,
           DeliverySacCode,
           UseUtgst,
           CAST (1 AS BIT) AS IsConfigured
    FROM   dbo.BranchTaxSettings
    WHERE  BranchId = @BranchId
           AND IsDeleted = @IsDeleted;
END
