CREATE PROCEDURE dbo.Report_GetShopSales
(
    @ShopId UNIQUEIDENTIFIER,
    @FromDate DATE,
    @ToDate DATE
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    WITH   ShopOrderSubtotals
    AS     (SELECT   shopOrder.Id AS ShopOrderId,
                     orderHeader.Id AS OrderId,
                     shopOrder.ShopId,
                     shopOrder.DeliveryFee,
                     orderHeader.DiscountAmount,
                     orderHeader.CurrencyCode,
                     document.SnapshotJson,
                     COALESCE (SUM(orderItem.LineTotal), 0) AS ShopSubtotal
            FROM     dbo.ShopOrders AS shopOrder
                     INNER JOIN
                     dbo.Orders AS orderHeader
                     ON orderHeader.Id = shopOrder.OrderId
                     LEFT OUTER JOIN
                     dbo.OrderDocumentCurrent AS document
                     ON document.OrderId = orderHeader.Id
                        AND document.IsDeleted = @IsDeleted
                     LEFT OUTER JOIN
                     dbo.OrderItems AS orderItem
                     ON orderItem.ShopOrderId = shopOrder.Id
                        AND orderItem.IsDeleted = @IsDeleted
            WHERE    shopOrder.IsDeleted = @IsDeleted
                     AND orderHeader.IsDeleted = @IsDeleted
                     AND orderHeader.OrderStatus <> 6
                     AND orderHeader.CreatedOn >= @FromDate
                     AND orderHeader.CreatedOn < DATEADD(DAY, 1, @ToDate)
            GROUP BY shopOrder.Id, shopOrder.ShopId, shopOrder.DeliveryFee, orderHeader.Id, orderHeader.DiscountAmount, orderHeader.CurrencyCode, document.SnapshotJson),
           ShopOrderTotals
    AS     (SELECT ShopOrderSubtotals.*,
                   SUM(ShopSubtotal) OVER (PARTITION BY OrderId) AS OrderSubtotal
            FROM   ShopOrderSubtotals),
           RecordedTotals
    AS     (SELECT totals.*,
                   COALESCE (saved.DiscountAmount, CASE WHEN totals.OrderSubtotal > 0 THEN ROUND(totals.DiscountAmount * totals.ShopSubtotal / totals.OrderSubtotal, 2) ELSE 0 END) AS ShopDiscount
            FROM   ShopOrderTotals AS totals OUTER APPLY (SELECT snapshot.DiscountAmount
                                                          FROM   OPENJSON (totals.SnapshotJson, '$.Shipments') WITH (ShopOrderId UNIQUEIDENTIFIER '$.ShopOrderId', DiscountAmount DECIMAL (12, 2) '$.DiscountAmount') AS snapshot
                                                          WHERE  snapshot.ShopOrderId = totals.ShopOrderId) AS saved)
    SELECT CASE WHEN COUNT(DISTINCT CurrencyCode) = 1 THEN MIN(CurrencyCode) END AS CurrencyCode,
           COUNT(*) AS OrderCount,
           COALESCE (SUM(ShopSubtotal), 0) AS Subtotal,
           COALESCE (SUM(DeliveryFee), 0) AS DeliveryFees,
           COALESCE (SUM(ShopDiscount), 0) AS Discounts,
           COALESCE (SUM(ShopSubtotal + DeliveryFee - ShopDiscount), 0) AS GrossTotal
    FROM   RecordedTotals
    WHERE  ShopId = @ShopId;
END
