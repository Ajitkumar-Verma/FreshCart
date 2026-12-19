CREATE PROCEDURE dbo.Report_GetPopularProducts
(
    @ShopId UNIQUEIDENTIFIER,
    @FromDate DATE,
    @ToDate DATE,
    @Take INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   TOP (@Take) orderHeader.CurrencyCode,
                         orderItem.ProductName,
                         orderItem.UnitName,
                         SUM(orderItem.Quantity) AS QuantitySold,
                         SUM(orderItem.LineTotal) AS SalesTotal,
                         COUNT(DISTINCT shopOrder.OrderId) AS OrderCount
    FROM     dbo.OrderItems AS orderItem
             INNER JOIN
             dbo.ShopOrders AS shopOrder
             ON shopOrder.Id = orderItem.ShopOrderId
             INNER JOIN
             dbo.Orders AS orderHeader
             ON orderHeader.Id = shopOrder.OrderId
    WHERE    shopOrder.ShopId = @ShopId
             AND shopOrder.IsDeleted = @IsDeleted
             AND orderItem.IsDeleted = @IsDeleted
             AND orderHeader.IsDeleted = @IsDeleted
             AND orderHeader.OrderStatus <> 6
             AND orderHeader.CreatedOn >= @FromDate
             AND orderHeader.CreatedOn < DATEADD(DAY, 1, @ToDate)
    GROUP BY orderItem.ProductName, orderItem.UnitName, orderHeader.CurrencyCode
    ORDER BY SUM(orderItem.Quantity) DESC, SUM(orderItem.LineTotal) DESC;
END
