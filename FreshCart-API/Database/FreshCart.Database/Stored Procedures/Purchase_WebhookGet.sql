CREATE PROCEDURE dbo.Purchase_WebhookGet
(
    @EventId NVARCHAR (128)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT EventId,
           BodyHash
    FROM   dbo.PaymentWebhookEvents WITH (UPDLOCK, HOLDLOCK)
    WHERE  EventId = @EventId
           AND IsDeleted = @IsDeleted;
END
