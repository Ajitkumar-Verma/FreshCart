CREATE PROCEDURE dbo.Report_GetOperationsMoney
    @ShopId UNIQUEIDENTIFIER = NULL,
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    WITH Cohort AS
    (
        SELECT purchase.Id,purchase.CurrencyCode FROM dbo.Orders purchase
        WHERE purchase.IsDeleted=0 AND purchase.CreatedOn>=@FromDate AND purchase.CreatedOn<DATEADD(DAY,1,@ToDate)
          AND (@ShopId IS NULL OR EXISTS(SELECT 1 FROM dbo.ShopOrders shipment
              WHERE shipment.OrderId=purchase.Id AND shipment.ShopId=@ShopId AND shipment.IsDeleted=0))
    ), PaymentAmounts AS
    (
        SELECT purchase.CurrencyCode,SUM(payment.Amount) Collected FROM Cohort purchase
        JOIN dbo.Payments payment ON payment.OrderId=purchase.Id AND payment.IsDeleted=0 AND payment.PaidAt IS NOT NULL
        GROUP BY purchase.CurrencyCode
        UNION ALL
        SELECT purchase.CurrencyCode,SUM(receipt.Amount) FROM Cohort purchase
        JOIN dbo.OrderBalanceReceipts receipt ON receipt.OrderId=purchase.Id GROUP BY purchase.CurrencyCode
    ), RefundAmounts AS
    (
        SELECT purchase.CurrencyCode,refund.Amount FROM Cohort purchase
        JOIN dbo.Payments payment ON payment.OrderId=purchase.Id
        JOIN dbo.Refunds refund ON refund.PaymentId=payment.Id AND refund.IsDeleted=0 AND refund.Status=1
        WHERE @ShopId IS NULL OR EXISTS(SELECT 1 FROM dbo.ReturnRequests request
          JOIN dbo.ShopOrders shipment ON shipment.Id=request.ShopOrderId AND shipment.IsDeleted=0
          WHERE request.RefundId=refund.Id AND request.IsDeleted=0 AND shipment.ShopId=@ShopId)
    )
    SELECT currencies.CurrencyCode,
      CASE WHEN @ShopId IS NULL THEN ISNULL((SELECT SUM(Collected) FROM PaymentAmounts amounts WHERE amounts.CurrencyCode=currencies.CurrencyCode),0) END Collected,
      ISNULL((SELECT SUM(Amount) FROM RefundAmounts refunds WHERE refunds.CurrencyCode=currencies.CurrencyCode),0) CompletedRefunds,
      (SELECT COUNT(*) FROM RefundAmounts refunds WHERE refunds.CurrencyCode=currencies.CurrencyCode) RefundCount
    FROM (SELECT DISTINCT CurrencyCode FROM Cohort) currencies ORDER BY currencies.CurrencyCode;
END;
