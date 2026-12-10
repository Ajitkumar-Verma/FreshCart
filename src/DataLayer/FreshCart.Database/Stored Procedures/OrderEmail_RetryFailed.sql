CREATE PROCEDURE dbo.OrderEmail_RetryFailed
(
    @Id UNIQUEIDENTIFIER,
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.OrderEmails
    SET    Status            = 0,
           Attempts          = 0,
           ManualRetryCount  = ManualRetryCount + 1,
           LastManualRetryBy = @ActorUserId,
           LastManualRetryOn = SYSUTCDATETIME(),
           NextAttemptAt     = SYSUTCDATETIME(),
           LeaseToken        = NULL,
           LeaseUntil        = NULL,
           UpdatedBy         = @ActorUserId,
           UpdatedOn         = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND Status = 3
           AND IsDeleted = @IsDeleted;
    SELECT CONVERT (BIT, CASE WHEN @@ROWCOUNT = 1 THEN 1 ELSE 0 END);
END
