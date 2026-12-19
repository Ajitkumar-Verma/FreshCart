CREATE PROCEDURE dbo.DeliverySlot_GetAvailability
(
    @ShopBranchId UNIQUEIDENTIFIER,
    @DeliveryDate VARCHAR (10)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    DECLARE @ParsedDeliveryDate AS DATE = TRY_CONVERT (DATE, @DeliveryDate, 23);
    IF @ParsedDeliveryDate IS NULL
        THROW 51022, 'The delivery date must use yyyy-MM-dd format.', 1;
    SELECT   slot.Id,
             slot.ShopBranchId,
             @ParsedDeliveryDate AS DeliveryDate,
             slot.StartsAt,
             slot.EndsAt,
             slot.Capacity,
             CONVERT (INT, COUNT(shopOrder.Id)) AS ReservedCount
    FROM     dbo.DeliverySlots AS slot
             LEFT OUTER JOIN
             dbo.ShopOrders AS shopOrder
             ON shopOrder.DeliverySlotId = slot.Id
                AND shopOrder.DeliveryDate = @ParsedDeliveryDate
                AND shopOrder.Status <> 6
                AND shopOrder.IsDeleted = @IsDeleted
    WHERE    slot.ShopBranchId = @ShopBranchId
             AND slot.IsActive = 1
             AND slot.IsDeleted = @IsDeleted
             AND @ParsedDeliveryDate >= CONVERT (DATE, SYSUTCDATETIME())
             AND (@ParsedDeliveryDate > CONVERT (DATE, SYSUTCDATETIME())
                  OR slot.StartsAt > CONVERT (TIME, SYSUTCDATETIME()))
    GROUP BY slot.Id, slot.ShopBranchId, slot.StartsAt, slot.EndsAt, slot.Capacity
    ORDER BY slot.StartsAt;
END
