CREATE PROCEDURE dbo.ShipmentTracking_Create
(
    @Id UNIQUEIDENTIFIER,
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

    INSERT INTO dbo.ShipmentTracking
    (
        Id,
        ShopOrderId,
        CarrierName,
        TrackingReference,
        TrackingUrl,
        DeliveryException,
        DeliveryConfirmation,
        CreatedBy,
        UpdatedOn
    )
    VALUES
    (
        @Id,
        @ShopOrderId,
        @CarrierName,
        @TrackingReference,
        @TrackingUrl,
        @DeliveryException,
        @DeliveryConfirmation,
        @ActorUserId,
        SYSUTCDATETIME()
    );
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
