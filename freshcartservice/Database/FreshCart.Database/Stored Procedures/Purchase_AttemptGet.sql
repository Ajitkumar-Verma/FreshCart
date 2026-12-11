CREATE PROCEDURE dbo.Purchase_AttemptGet
(
    @UserId UNIQUEIDENTIFIER,
    @RequestId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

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
           AND IsDeleted = @IsDeleted;
END
