CREATE PROCEDURE dbo.Purchase_AttemptAcquire
    @Id UNIQUEIDENTIFIER, @LeaseId UNIQUEIDENTIFIER, @LeaseUntil DATETIME2 (7), @State TINYINT
AS
BEGIN
    UPDATE dbo.CheckoutAttempts
    SET    LeaseId    = @LeaseId,
           LeaseUntil = @LeaseUntil,
           State      = @State,
           UpdatedOn  = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND IsDeleted = 0;
END;
