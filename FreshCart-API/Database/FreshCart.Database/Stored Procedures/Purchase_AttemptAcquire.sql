CREATE PROCEDURE dbo.Purchase_AttemptAcquire
(
    @Id UNIQUEIDENTIFIER,
    @LeaseId UNIQUEIDENTIFIER,
    @LeaseUntil DATETIME2 (7),
    @State TINYINT
)
AS
BEGIN
    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.CheckoutAttempts
    SET    LeaseId    = @LeaseId,
           LeaseUntil = @LeaseUntil,
           State      = @State,
           UpdatedOn  = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND IsDeleted = @IsDeleted;
END
