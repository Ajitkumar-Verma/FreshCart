CREATE PROCEDURE dbo.Purchase_PaymentChecked
    @PaymentId UNIQUEIDENTIFIER
AS
BEGIN
    UPDATE dbo.Payments
    SET    LastReconciledAt = SYSUTCDATETIME()
    WHERE  Id = @PaymentId
           AND IsDeleted = 0;
END;
