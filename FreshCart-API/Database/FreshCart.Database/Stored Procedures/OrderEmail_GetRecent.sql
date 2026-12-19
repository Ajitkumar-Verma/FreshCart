CREATE PROCEDURE dbo.OrderEmail_GetRecent
(
    @Take INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   TOP (@Take) email.Id,
                         email.OrderId,
                         email.UserId,
                         email.Recipient,
                         email.Title,
                         email.Message,
                         email.Status,
                         email.Attempts,
                         email.ManualRetryCount,
                         retryActor.DisplayName AS LastManualRetryByDisplayName,
                         email.LastManualRetryOn,
                         email.CreatedOn,
                         email.SentAt
    FROM     dbo.OrderEmails AS email
             LEFT OUTER JOIN
             dbo.Users AS retryActor
             ON retryActor.Id = email.LastManualRetryBy
    WHERE    email.IsDeleted = @IsDeleted
    ORDER BY email.InternalId DESC;
END
