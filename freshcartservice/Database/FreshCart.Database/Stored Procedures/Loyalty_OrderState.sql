CREATE PROCEDURE dbo.Loyalty_OrderState
(
    @OrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT purchase.UserId,
           purchase.RewardsEligible AS Eligible,
           purchase.RewardsRedeemed AS RedeemedPoints,
           checkState.NextCheckOn,
           CONVERT (BIT, CASE WHEN EXISTS (SELECT 1
                                           FROM   dbo.ShopOrders
                                           WHERE  OrderId = @OrderId
                                                  AND IsDeleted = @IsDeleted)
                                   AND NOT EXISTS (SELECT 1
                                                   FROM   dbo.ShopOrders
                                                   WHERE  OrderId = @OrderId
                                                          AND IsDeleted = @IsDeleted
                                                          AND Status <> 5) THEN 1 ELSE 0 END) AS AllDelivered,
           ISNULL((SELECT SUM(Amount)
                   FROM   dbo.Payments
                   WHERE  OrderId = @OrderId
                          AND IsDeleted = @IsDeleted
                          AND PaidAt IS NOT NULL), 0) AS PrimaryPaid,
           ISNULL((SELECT SUM(Amount)
                   FROM   dbo.Payments
                   WHERE  OrderId = @OrderId
                          AND IsDeleted = @IsDeleted
                          AND PaidAt IS NOT NULL), 0) + ISNULL((SELECT SUM(Amount)
                                                                FROM   dbo.OrderBalanceReceipts
                                                                WHERE  OrderId = @OrderId), 0) AS CashPaid,
           ISNULL((SELECT SUM(refund.Amount)
                   FROM   dbo.Refunds AS refund
                          INNER JOIN
                          dbo.Payments AS payment
                          ON payment.Id = refund.PaymentId
                   WHERE  payment.OrderId = @OrderId
                          AND refund.IsDeleted = @IsDeleted
                          AND refund.Status = 1), 0) AS CashRefunded,
           ISNULL((SELECT SUM(refund.Amount)
                   FROM   dbo.Refunds AS refund
                          INNER JOIN
                          dbo.Payments AS payment
                          ON payment.Id = refund.PaymentId
                   WHERE  payment.OrderId = @OrderId
                          AND refund.IsDeleted = @IsDeleted
                          AND refund.Status = 1
                          AND refund.SourceKind <> 1), 0) AS CustomerRefunded,
           ISNULL((SELECT SUM(CONVERT (BIGINT, Points))
                   FROM   dbo.LoyaltyLedger
                   WHERE  OrderId = @OrderId
                          AND Kind = 1), 0) AS EarnedPosted,
           ISNULL((SELECT SUM(CONVERT (BIGINT, Points))
                   FROM   dbo.LoyaltyLedger
                   WHERE  OrderId = @OrderId
                          AND Kind = 3), 0) AS ReturnedPosted,
           -ISNULL((SELECT SUM(CONVERT (BIGINT, Points))
                    FROM   dbo.LoyaltyLedger
                    WHERE  OrderId = @OrderId
                           AND Kind = 2), 0) AS RedeemedPosted
    FROM   dbo.Orders AS purchase
           INNER JOIN
           dbo.LoyaltyOrderChecks AS checkState WITH (UPDLOCK, HOLDLOCK)
           ON checkState.OrderId = purchase.Id
    WHERE  purchase.Id = @OrderId;
END
