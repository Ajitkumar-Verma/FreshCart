CREATE PROCEDURE dbo.Refund_GetCompletedAmount
(
    @PaymentId UNIQUEIDENTIFIER,
    @CompletedStatus TINYINT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT COALESCE (SUM(Amount), 0)
    FROM   dbo.Refunds
    WHERE  PaymentId = @PaymentId
           AND Status = @CompletedStatus
           AND IsDeleted = @IsDeleted;
END
