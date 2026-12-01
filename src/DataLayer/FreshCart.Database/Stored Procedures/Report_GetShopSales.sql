CREATE PROCEDURE dbo.Report_GetShopSales
    @ShopId UNIQUEIDENTIFIER,
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    WITH ShopOrderSubtotals AS
    (
        SELECT shopOrder.Id AS ShopOrderId,
               orderHeader.Id AS OrderId,
               shopOrder.ShopId,
               shopOrder.DeliveryFee,
               orderHeader.DiscountAmount,
               COALESCE(SUM(orderItem.LineTotal), 0) AS ShopSubtotal
        FROM dbo.ShopOrders AS shopOrder
        INNER JOIN dbo.Orders AS orderHeader ON orderHeader.Id = shopOrder.OrderId
        LEFT JOIN dbo.OrderItems AS orderItem ON orderItem.ShopOrderId = shopOrder.Id AND orderItem.IsDeleted = 0
        WHERE shopOrder.IsDeleted = 0
          AND orderHeader.IsDeleted = 0
          AND orderHeader.OrderStatus <> 6
          AND orderHeader.CreatedOn >= @FromDate
          AND orderHeader.CreatedOn < DATEADD(DAY, 1, @ToDate)
        GROUP BY shopOrder.Id, shopOrder.ShopId, shopOrder.DeliveryFee, orderHeader.Id, orderHeader.DiscountAmount
    ),
    ShopOrderTotals AS
    (
        SELECT ShopOrderSubtotals.*,
               SUM(ShopSubtotal) OVER (PARTITION BY OrderId) AS OrderSubtotal
        FROM ShopOrderSubtotals
    )
    SELECT COUNT(*) AS OrderCount,
           COALESCE(SUM(ShopSubtotal), 0) AS Subtotal,
           COALESCE(SUM(DeliveryFee), 0) AS DeliveryFees,
           COALESCE(SUM(CASE WHEN OrderSubtotal > 0 THEN DiscountAmount * ShopSubtotal / OrderSubtotal ELSE 0 END), 0) AS Discounts,
           COALESCE(SUM(ShopSubtotal + DeliveryFee - CASE WHEN OrderSubtotal > 0 THEN DiscountAmount * ShopSubtotal / OrderSubtotal ELSE 0 END), 0) AS GrossTotal
    FROM ShopOrderTotals
    WHERE ShopId = @ShopId;
END;
