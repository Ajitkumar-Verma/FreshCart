CREATE PROCEDURE dbo.Purchase_AttemptCreate
(
    @Id UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER,
    @RequestId UNIQUEIDENTIFIER,
    @RequestHash CHAR (64),
    @SnapshotHash CHAR (64),
    @OrderId UNIQUEIDENTIFIER,
    @Amount DECIMAL (12, 2),
    @CurrencyCode CHAR (3),
    @PaymentMethod TINYINT,
    @State TINYINT,
    @LeaseId UNIQUEIDENTIFIER,
    @LeaseUntil DATETIME2 (7)
)
AS
BEGIN
    INSERT INTO dbo.CheckoutAttempts
    (
        Id,
        UserId,
        RequestId,
        RequestHash,
        SnapshotHash,
        OrderId,
        Amount,
        CurrencyCode,
        PaymentMethod,
        State,
        LeaseId,
        LeaseUntil,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @UserId,
        @RequestId,
        @RequestHash,
        @SnapshotHash,
        @OrderId,
        @Amount,
        @CurrencyCode,
        @PaymentMethod,
        @State,
        @LeaseId,
        @LeaseUntil,
        @UserId
    );
END
