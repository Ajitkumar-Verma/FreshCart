CREATE PROCEDURE dbo.OrderEmail_GetRecent
    @Take INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Take) email.Id, email.OrderId, email.UserId, email.Recipient, email.Title, email.Message,
           email.Status, email.Attempts, email.ManualRetryCount,
           retryActor.DisplayName AS LastManualRetryByDisplayName, email.LastManualRetryOn,
           email.CreatedOn, email.SentAt
    FROM dbo.OrderEmails AS email
    LEFT JOIN dbo.AspNetUsers AS retryActor ON retryActor.Id = email.LastManualRetryBy
    WHERE email.IsDeleted = 0
    ORDER BY email.InternalId DESC;
END;

