CREATE PROCEDURE dbo.Report_GetSlotUtilization
    @ShopId UNIQUEIDENTIFIER = NULL,
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    WITH DailyBookings AS
    (
        SELECT shipment.DeliverySlotId,shipment.DeliveryDate,COUNT(*) Bookings FROM dbo.ShopOrders shipment
        JOIN dbo.Orders purchase ON purchase.Id=shipment.OrderId AND purchase.IsDeleted=0
        WHERE shipment.IsDeleted=0 AND shipment.Status<>6 AND (@ShopId IS NULL OR shipment.ShopId=@ShopId)
          AND shipment.DeliveryDate>=@FromDate AND shipment.DeliveryDate<=@ToDate
        GROUP BY shipment.DeliverySlotId,shipment.DeliveryDate
    )
    SELECT TOP(1001) slot.Id,shop.Name ShopName,branch.Name BranchName,slot.StartsAt,slot.EndsAt,
        slot.Capacity CurrentDailyCapacity,CONVERT(BIGINT,slot.Capacity)*(DATEDIFF(DAY,@FromDate,@ToDate)+1) ReferenceCapacity,
        ISNULL(SUM(CONVERT(BIGINT,bookings.Bookings)),0) Bookings,ISNULL(MAX(bookings.Bookings),0) PeakDailyBookings
    FROM dbo.DeliverySlots slot JOIN dbo.ShopBranches branch ON branch.Id=slot.ShopBranchId
    JOIN dbo.Shops shop ON shop.Id=branch.ShopId
    LEFT JOIN DailyBookings bookings ON bookings.DeliverySlotId=slot.Id
    WHERE (@ShopId IS NULL OR branch.ShopId=@ShopId)
      AND ((slot.IsDeleted=0 AND slot.IsActive=1 AND branch.IsDeleted=0 AND branch.IsActive=1 AND shop.IsDeleted=0) OR bookings.Bookings IS NOT NULL)
    GROUP BY slot.Id,shop.Name,branch.Name,slot.StartsAt,slot.EndsAt,slot.Capacity
    ORDER BY shop.Name,branch.Name,slot.StartsAt,slot.Id;
END;
