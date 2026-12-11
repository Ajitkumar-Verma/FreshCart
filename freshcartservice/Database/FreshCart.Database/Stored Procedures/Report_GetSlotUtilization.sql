CREATE PROCEDURE dbo.Report_GetSlotUtilization
(
    @ShopId UNIQUEIDENTIFIER=NULL,
    @FromDate DATE,
    @ToDate DATE
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    WITH     DailyBookings
    AS       (SELECT   shipment.DeliverySlotId,
                       shipment.DeliveryDate,
                       COUNT(*) AS Bookings
              FROM     dbo.ShopOrders AS shipment
                       INNER JOIN
                       dbo.Orders AS purchase
                       ON purchase.Id = shipment.OrderId
                          AND purchase.IsDeleted = @IsDeleted
              WHERE    shipment.IsDeleted = @IsDeleted
                       AND shipment.Status <> 6
                       AND (@ShopId IS NULL
                            OR shipment.ShopId = @ShopId)
                       AND shipment.DeliveryDate >= @FromDate
                       AND shipment.DeliveryDate <= @ToDate
              GROUP BY shipment.DeliverySlotId, shipment.DeliveryDate)
    SELECT   TOP (1001) slot.Id,
                        shop.Name AS ShopName,
                        branch.Name AS BranchName,
                        slot.StartsAt,
                        slot.EndsAt,
                        slot.Capacity AS CurrentDailyCapacity,
                        CONVERT (BIGINT, slot.Capacity) * (DATEDIFF(DAY, @FromDate, @ToDate) + 1) AS ReferenceCapacity,
                        ISNULL(SUM(CONVERT (BIGINT, bookings.Bookings)), 0) AS Bookings,
                        ISNULL(MAX(bookings.Bookings), 0) AS PeakDailyBookings
    FROM     dbo.DeliverySlots AS slot
             INNER JOIN
             dbo.ShopBranches AS branch
             ON branch.Id = slot.ShopBranchId
             INNER JOIN
             dbo.Shops AS shop
             ON shop.Id = branch.ShopId
             LEFT OUTER JOIN
             DailyBookings AS bookings
             ON bookings.DeliverySlotId = slot.Id
    WHERE    (@ShopId IS NULL
              OR branch.ShopId = @ShopId)
             AND ((slot.IsDeleted = @IsDeleted
                   AND slot.IsActive = 1
                   AND branch.IsDeleted = @IsDeleted
                   AND branch.IsActive = 1
                   AND shop.IsDeleted = @IsDeleted)
                  OR bookings.Bookings IS NOT NULL)
    GROUP BY slot.Id, shop.Name, branch.Name, slot.StartsAt, slot.EndsAt, slot.Capacity
    ORDER BY shop.Name, branch.Name, slot.StartsAt, slot.Id;
END
