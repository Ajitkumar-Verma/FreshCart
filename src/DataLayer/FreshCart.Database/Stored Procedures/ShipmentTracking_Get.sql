CREATE PROCEDURE dbo.ShipmentTracking_Get
    @ShopOrderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ShopOrderId,
           CarrierName,
           TrackingReference,
           TrackingUrl,
           DeliveryException,
           DeliveryConfirmation,
           UpdatedOn
    FROM   dbo.ShipmentTracking WITH (UPDLOCK, HOLDLOCK)
    WHERE  ShopOrderId = @ShopOrderId
           AND IsDeleted = 0;
END;
