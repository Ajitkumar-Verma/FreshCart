CREATE PROCEDURE dbo.OrderEmail_Complete
    @Id UNIQUEIDENTIFIER,
    @LeaseToken UNIQUEIDENTIFIER,
    @Status TINYINT,
    @NextAttemptAt DATETIME2(7)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.OrderEmails
    SET Status = @Status, NextAttemptAt = @NextAttemptAt,
        SentAt = CASE WHEN @Status = 2 THEN SYSUTCDATETIME() ELSE SentAt END,
        LeaseToken = NULL, LeaseUntil = NULL, UpdatedOn = SYSUTCDATETIME()
    WHERE Id = @Id AND LeaseToken = @LeaseToken AND IsDeleted = 0;
END;

