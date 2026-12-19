CREATE PROCEDURE dbo.ShipmentTracking_Update
(
    @ShopOrderId UNIQUEIDENTIFIER,
    @CarrierName NVARCHAR (120)=NULL,
    @TrackingReference NVARCHAR (160)=NULL,
    @TrackingUrl NVARCHAR (1500)=NULL,
    @DeliveryException NVARCHAR (1000)=NULL,
    @DeliveryConfirmation NVARCHAR (250)=NULL,
    @ActorUserId UNIQUEIDENTIFIER=NULL,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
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

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
