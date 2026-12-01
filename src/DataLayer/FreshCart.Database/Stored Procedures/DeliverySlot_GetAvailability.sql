CREATE PROCEDURE dbo.DeliverySlot_GetAvailability
    @ShopBranchId UNIQUEIDENTIFIER,
    @DeliveryDate VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ParsedDeliveryDate DATE = TRY_CONVERT(DATE, @DeliveryDate, 23);
    IF @ParsedDeliveryDate IS NULL
        THROW 51022, 'The delivery date must use yyyy-MM-dd format.', 1;

    SELECT slot.Id,
           slot.ShopBranchId,
           @ParsedDeliveryDate AS DeliveryDate,
           slot.StartsAt,
           slot.EndsAt,
           slot.Capacity,
           CONVERT(INT, COUNT(shopOrder.Id)) AS ReservedCount
    FROM dbo.DeliverySlots AS slot
    LEFT JOIN dbo.ShopOrders AS shopOrder
        ON shopOrder.DeliverySlotId = slot.Id
        AND shopOrder.DeliveryDate = @ParsedDeliveryDate
        AND shopOrder.Status <> 6
        AND shopOrder.IsDeleted = 0
    WHERE slot.ShopBranchId = @ShopBranchId
      AND slot.IsActive = 1
      AND slot.IsDeleted = 0
      AND @ParsedDeliveryDate >= CONVERT(date, SYSUTCDATETIME())
      AND (@ParsedDeliveryDate > CONVERT(date, SYSUTCDATETIME()) OR slot.StartsAt > CONVERT(time, SYSUTCDATETIME()))
    GROUP BY slot.Id, slot.ShopBranchId, slot.StartsAt, slot.EndsAt, slot.Capacity
    ORDER BY slot.StartsAt;
END;
