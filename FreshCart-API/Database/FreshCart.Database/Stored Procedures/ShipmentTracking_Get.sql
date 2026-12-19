CREATE PROCEDURE dbo.ShipmentTracking_Get
(
    @ShopOrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT ShopOrderId,
           CarrierName,
           TrackingReference,
           TrackingUrl,
           DeliveryException,
           DeliveryConfirmation,
           UpdatedOn
    FROM   dbo.ShipmentTracking WITH (UPDLOCK, HOLDLOCK)
    WHERE  ShopOrderId = @ShopOrderId
           AND IsDeleted = @IsDeleted;
END
