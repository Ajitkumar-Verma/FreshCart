CREATE PROCEDURE dbo.Report_GetPlatformSales
(
    @FromDate DATE,
    @ToDate DATE
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT CASE WHEN COUNT(DISTINCT orderHeader.CurrencyCode) = 1 THEN MIN(orderHeader.CurrencyCode) END AS CurrencyCode,
           COUNT(*) AS OrderCount,
           COALESCE (SUM(orderHeader.Subtotal), 0) AS Subtotal,
           COALESCE (SUM(orderHeader.DeliveryFee), 0) AS DeliveryFees,
           COALESCE (SUM(orderHeader.DiscountAmount), 0) AS Discounts,
           COALESCE (SUM(orderHeader.GrandTotal), 0) AS GrossTotal
    FROM   dbo.Orders AS orderHeader
    WHERE  orderHeader.IsDeleted = @IsDeleted
           AND orderHeader.OrderStatus <> 6
           AND orderHeader.CreatedOn >= @FromDate
           AND orderHeader.CreatedOn < DATEADD(DAY, 1, @ToDate);
END
