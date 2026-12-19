CREATE PROCEDURE dbo.Purchase_PaymentGetGateway
(
    @GatewayOrderId NVARCHAR (80)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT payment.Id,
           payment.OrderId,
           payment.Method,
           payment.Status,
           payment.Amount,
           payment.GatewayReference,
           COALESCE (payment.GatewayOrderId, payment.GatewayReference) AS GatewayOrderId,
           payment.PaidAt
    FROM   dbo.Payments AS payment WITH (UPDLOCK, HOLDLOCK)
    WHERE  (payment.GatewayOrderId COLLATE Latin1_General_100_BIN2 = @GatewayOrderId COLLATE Latin1_General_100_BIN2
            OR payment.GatewayOrderId IS NULL
               AND payment.GatewayReference COLLATE Latin1_General_100_BIN2 = @GatewayOrderId COLLATE Latin1_General_100_BIN2)
           AND payment.Method = 1
           AND payment.IsDeleted = @IsDeleted;
END
