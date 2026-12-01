CREATE PROCEDURE dbo.Report_GetPlatformSales
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(*) AS OrderCount,
           COALESCE(SUM(orderHeader.Subtotal), 0) AS Subtotal,
           COALESCE(SUM(orderHeader.DeliveryFee), 0) AS DeliveryFees,
           COALESCE(SUM(orderHeader.DiscountAmount), 0) AS Discounts,
           COALESCE(SUM(orderHeader.GrandTotal), 0) AS GrossTotal
    FROM dbo.Orders AS orderHeader
    WHERE orderHeader.IsDeleted = 0
      AND orderHeader.OrderStatus <> 6
      AND orderHeader.CreatedOn >= @FromDate
      AND orderHeader.CreatedOn < DATEADD(DAY, 1, @ToDate);
END;
