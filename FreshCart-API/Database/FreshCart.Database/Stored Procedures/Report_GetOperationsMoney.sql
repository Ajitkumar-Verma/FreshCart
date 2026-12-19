CREATE PROCEDURE dbo.Report_GetOperationsMoney
(
    @ShopId UNIQUEIDENTIFIER=NULL,
    @FromDate DATE,
    @ToDate DATE
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    WITH     Cohort
    AS       (SELECT purchase.Id,
                     purchase.CurrencyCode
              FROM   dbo.Orders AS purchase
              WHERE  purchase.IsDeleted = @IsDeleted
                     AND purchase.CreatedOn >= @FromDate
                     AND purchase.CreatedOn < DATEADD(DAY, 1, @ToDate)
                     AND (@ShopId IS NULL
                          OR EXISTS (SELECT 1
                                     FROM   dbo.ShopOrders AS shipment
                                     WHERE  shipment.OrderId = purchase.Id
                                            AND shipment.ShopId = @ShopId
                                            AND shipment.IsDeleted = @IsDeleted))),
             PaymentAmounts
    AS       (SELECT   purchase.CurrencyCode,
                       SUM(payment.Amount) AS Collected
              FROM     Cohort AS purchase
                       INNER JOIN
                       dbo.Payments AS payment
                       ON payment.OrderId = purchase.Id
                          AND payment.IsDeleted = @IsDeleted
                          AND payment.PaidAt IS NOT NULL
              GROUP BY purchase.CurrencyCode
              UNION ALL
              SELECT   purchase.CurrencyCode,
                       SUM(receipt.Amount)
              FROM     Cohort AS purchase
                       INNER JOIN
                       dbo.OrderBalanceReceipts AS receipt
                       ON receipt.OrderId = purchase.Id
              GROUP BY purchase.CurrencyCode),
             RefundAmounts
    AS       (SELECT purchase.CurrencyCode,
                     refund.Amount
              FROM   Cohort AS purchase
                     INNER JOIN
                     dbo.Payments AS payment
                     ON payment.OrderId = purchase.Id
                     INNER JOIN
                     dbo.Refunds AS refund
                     ON refund.PaymentId = payment.Id
                        AND refund.IsDeleted = @IsDeleted
                        AND refund.Status = 1
              WHERE  @ShopId IS NULL
                     OR EXISTS (SELECT 1
                                FROM   dbo.ReturnRequests AS request
                                       INNER JOIN
                                       dbo.ShopOrders AS shipment
                                       ON shipment.Id = request.ShopOrderId
                                          AND shipment.IsDeleted = @IsDeleted
                                WHERE  request.RefundId = refund.Id
                                       AND request.IsDeleted = @IsDeleted
                                       AND shipment.ShopId = @ShopId))
    SELECT   currencies.CurrencyCode,
             CASE WHEN @ShopId IS NULL THEN ISNULL((SELECT SUM(Collected)
                                                    FROM   PaymentAmounts AS amounts
                                                    WHERE  amounts.CurrencyCode = currencies.CurrencyCode), 0) END AS Collected,
             ISNULL((SELECT SUM(Amount)
                     FROM   RefundAmounts AS refunds
                     WHERE  refunds.CurrencyCode = currencies.CurrencyCode), 0) AS CompletedRefunds,
             (SELECT COUNT(*)
              FROM   RefundAmounts AS refunds
              WHERE  refunds.CurrencyCode = currencies.CurrencyCode) AS RefundCount
    FROM     (SELECT DISTINCT CurrencyCode
              FROM   Cohort) AS currencies
    ORDER BY currencies.CurrencyCode;
END
