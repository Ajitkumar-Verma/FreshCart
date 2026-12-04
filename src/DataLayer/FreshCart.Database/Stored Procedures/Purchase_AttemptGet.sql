CREATE PROCEDURE dbo.Purchase_AttemptGet
    @UserId UNIQUEIDENTIFIER, @RequestId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id,
           UserId,
           RequestId,
           RequestHash,
           SnapshotHash,
           OrderId,
           Amount,
           CurrencyCode,
           PaymentMethod,
           State,
           GatewayOrderId,
           LeaseId,
           LeaseUntil
    FROM   dbo.CheckoutAttempts WITH (UPDLOCK, HOLDLOCK)
    WHERE  UserId = @UserId
           AND RequestId = @RequestId
           AND IsDeleted = 0;
END;
