CREATE PROCEDURE dbo.Refund_Create
(
    @Id UNIQUEIDENTIFIER,
    @PaymentId UNIQUEIDENTIFIER,
    @Amount DECIMAL (12, 2),
    @Reason NVARCHAR (500),
    @Status TINYINT,
    @PendingStatus TINYINT,
    @CreatedBy UNIQUEIDENTIFIER,
    @SourceKind TINYINT=0,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.Refunds (Id, PaymentId, Amount, Reason, Status, CreatedBy, SourceKind)
    VALUES                  (@Id, @PaymentId, @Amount, @Reason, @PendingStatus, @CreatedBy, @SourceKind);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
