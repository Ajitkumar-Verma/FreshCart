CREATE PROCEDURE dbo.Loyalty_Track
(
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.LoyaltyOrderChecks
    (
        Id,
        OrderId
    )
    VALUES
    (
        @Id,
        @OrderId
    );
END
