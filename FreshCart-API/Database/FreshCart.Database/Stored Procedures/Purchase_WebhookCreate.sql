CREATE PROCEDURE dbo.Purchase_WebhookCreate
(
    @Id UNIQUEIDENTIFIER,
    @EventId NVARCHAR (128),
    @BodyHash CHAR (64),
    @OrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    INSERT INTO dbo.PaymentWebhookEvents
    (
        Id,
        EventId,
        BodyHash,
        OrderId
    )
    VALUES
    (
        @Id,
        @EventId,
        @BodyHash,
        @OrderId
    );
END
