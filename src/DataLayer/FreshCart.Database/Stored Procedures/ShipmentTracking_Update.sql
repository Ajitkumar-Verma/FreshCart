CREATE PROCEDURE dbo.ShipmentTracking_Update
(
    @ShopOrderId UNIQUEIDENTIFIER,
    @CarrierName NVARCHAR (120)=NULL,
    @TrackingReference NVARCHAR (160)=NULL,
    @TrackingUrl NVARCHAR (1500)=NULL,
    @DeliveryException NVARCHAR (1000)=NULL,
    @DeliveryConfirmation NVARCHAR (250)=NULL,
    @ActorUserId UNIQUEIDENTIFIER=NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.ShipmentTracking
    SET    CarrierName          = @CarrierName,
           TrackingReference    = @TrackingReference,
           TrackingUrl          = @TrackingUrl,
           DeliveryException    = @DeliveryException,
           DeliveryConfirmation = @DeliveryConfirmation,
           UpdatedBy            = @ActorUserId,
           UpdatedOn            = SYSUTCDATETIME()
    WHERE  ShopOrderId = @ShopOrderId
           AND IsDeleted = @IsDeleted;
    SELECT ShopOrderId,
           CarrierName,
           TrackingReference,
           TrackingUrl,
           DeliveryException,
           DeliveryConfirmation,
           UpdatedOn
    FROM   dbo.ShipmentTracking
    WHERE  ShopOrderId = @ShopOrderId
           AND IsDeleted = @IsDeleted;
END
