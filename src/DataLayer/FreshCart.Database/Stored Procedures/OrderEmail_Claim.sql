CREATE PROCEDURE dbo.OrderEmail_Claim
(
    @LeaseToken UNIQUEIDENTIFIER,
    @LeaseSeconds INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    WITH candidate
    AS   (SELECT   TOP (1) queued.*
          FROM     dbo.OrderEmails AS queued WITH (UPDLOCK, READPAST, ROWLOCK)
          WHERE    queued.IsDeleted = @IsDeleted
                   AND queued.Status IN (0, 1)
                   AND queued.NextAttemptAt <= SYSUTCDATETIME()
                   AND (queued.LeaseUntil IS NULL
                        OR queued.LeaseUntil < SYSUTCDATETIME())
                   AND NOT EXISTS (SELECT 1
                                   FROM   dbo.OrderEmails AS earlier
                                   WHERE  earlier.OrderId = queued.OrderId
                                          AND earlier.InternalId < queued.InternalId
                                          AND earlier.Status IN (0, 1)
                                          AND earlier.IsDeleted = @IsDeleted)
          ORDER BY queued.InternalId)
    UPDATE candidate
    SET    Status     = 1,
           Attempts   = Attempts + 1,
           LeaseToken = @LeaseToken,
           LeaseUntil = DATEADD(SECOND, @LeaseSeconds, SYSUTCDATETIME()),
           UpdatedOn  = SYSUTCDATETIME()
    OUTPUT inserted.Id, inserted.OrderId, inserted.UserId, inserted.Recipient, inserted.Title, inserted.Message, inserted.Status, inserted.Attempts, inserted.LeaseToken, inserted.CreatedOn, inserted.SentAt;
END
