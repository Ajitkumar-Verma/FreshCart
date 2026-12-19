CREATE PROCEDURE dbo.Purchase_PaymentChecked
(
    @PaymentId UNIQUEIDENTIFIER
)
AS
BEGIN
    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Payments
    SET    LastReconciledAt = SYSUTCDATETIME()
    WHERE  Id = @PaymentId
           AND IsDeleted = @IsDeleted;
END
