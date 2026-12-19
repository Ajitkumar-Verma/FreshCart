CREATE PROCEDURE dbo.OrderEmail_GetClaimed
(
    @LeaseToken UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IsDeleted AS BIT = 0;
    SELECT Id,
           OrderId,
           UserId,
           Recipient,
           Title,
           Message,
           Status,
           Attempts,
           LeaseToken,
           CreatedOn,
           SentAt
    FROM   dbo.OrderEmails
    WHERE  LeaseToken = @LeaseToken
           AND IsDeleted = @IsDeleted;
END
