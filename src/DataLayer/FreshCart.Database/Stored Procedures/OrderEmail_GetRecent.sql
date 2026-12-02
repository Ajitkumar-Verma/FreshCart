CREATE PROCEDURE dbo.OrderEmail_GetRecent
    @Take INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Take) Id, OrderId, UserId, Recipient, Title, Message, Status, Attempts, CreatedOn, SentAt
    FROM dbo.OrderEmails
    WHERE IsDeleted = 0
    ORDER BY InternalId DESC;
END;

