CREATE PROCEDURE dbo.DeliverySlot_GetAvailability
    @ShopBranchId UNIQUEIDENTIFIER,
    @DeliveryDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT slot.Id,
           slot.ShopBranchId,
           @DeliveryDate AS DeliveryDate,
           slot.StartsAt,
           slot.EndsAt,
           slot.Capacity,
           CONVERT(INT, COUNT(shopOrder.Id)) AS ReservedCount
    FROM dbo.DeliverySlots AS slot
    LEFT JOIN dbo.ShopOrders AS shopOrder
        ON shopOrder.DeliverySlotId = slot.Id
        AND shopOrder.DeliveryDate = @DeliveryDate
        AND shopOrder.Status <> 6
        AND shopOrder.IsDeleted = 0
    WHERE slot.ShopBranchId = @ShopBranchId
      AND slot.IsActive = 1
      AND slot.IsDeleted = 0
      AND @DeliveryDate >= CONVERT(date, SYSUTCDATETIME())
      AND (@DeliveryDate > CONVERT(date, SYSUTCDATETIME()) OR slot.StartsAt > CONVERT(time, SYSUTCDATETIME()))
    GROUP BY slot.Id, slot.ShopBranchId, slot.StartsAt, slot.EndsAt, slot.Capacity
    ORDER BY slot.StartsAt;
END;
