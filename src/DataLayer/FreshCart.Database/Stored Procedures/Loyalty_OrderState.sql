CREATE PROCEDURE dbo.Loyalty_OrderState @OrderId UNIQUEIDENTIFIER
AS
BEGIN
 SET NOCOUNT ON;
 SELECT purchase.UserId,purchase.RewardsEligible AS Eligible,purchase.RewardsRedeemed AS RedeemedPoints,checkState.NextCheckOn,
 CONVERT(bit,CASE WHEN EXISTS(SELECT 1 FROM dbo.ShopOrders WHERE OrderId=@OrderId AND IsDeleted=0)
 AND NOT EXISTS(SELECT 1 FROM dbo.ShopOrders WHERE OrderId=@OrderId AND IsDeleted=0 AND Status<>5) THEN 1 ELSE 0 END) AS AllDelivered,
 ISNULL((SELECT SUM(Amount) FROM dbo.Payments WHERE OrderId=@OrderId AND IsDeleted=0 AND PaidAt IS NOT NULL),0) AS PrimaryPaid,
 ISNULL((SELECT SUM(Amount) FROM dbo.Payments WHERE OrderId=@OrderId AND IsDeleted=0 AND PaidAt IS NOT NULL),0)
 +ISNULL((SELECT SUM(Amount) FROM dbo.OrderBalanceReceipts WHERE OrderId=@OrderId),0) AS CashPaid,
 ISNULL((SELECT SUM(refund.Amount) FROM dbo.Refunds refund JOIN dbo.Payments payment ON payment.Id=refund.PaymentId WHERE payment.OrderId=@OrderId AND refund.IsDeleted=0 AND refund.Status=1),0) AS CashRefunded,
 ISNULL((SELECT SUM(refund.Amount) FROM dbo.Refunds refund JOIN dbo.Payments payment ON payment.Id=refund.PaymentId WHERE payment.OrderId=@OrderId AND refund.IsDeleted=0 AND refund.Status=1 AND refund.SourceKind<>1),0) AS CustomerRefunded,
 ISNULL((SELECT SUM(CONVERT(BIGINT,Points)) FROM dbo.LoyaltyLedger WHERE OrderId=@OrderId AND Kind=1),0) AS EarnedPosted,
 ISNULL((SELECT SUM(CONVERT(BIGINT,Points)) FROM dbo.LoyaltyLedger WHERE OrderId=@OrderId AND Kind=3),0) AS ReturnedPosted,
 -ISNULL((SELECT SUM(CONVERT(BIGINT,Points)) FROM dbo.LoyaltyLedger WHERE OrderId=@OrderId AND Kind=2),0) AS RedeemedPosted
 FROM dbo.Orders purchase JOIN dbo.LoyaltyOrderChecks checkState WITH(UPDLOCK,HOLDLOCK) ON checkState.OrderId=purchase.Id WHERE purchase.Id=@OrderId;
END;
