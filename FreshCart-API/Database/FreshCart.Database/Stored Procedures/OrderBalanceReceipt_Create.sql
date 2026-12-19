CREATE PROCEDURE dbo.OrderBalanceReceipt_Create
(
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @Amount DECIMAL (12, 2),
    @ReceiptReference NVARCHAR (200),
    @CreatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT  dbo.OrderBalanceReceipts
    (
        Id,
        OrderId,
        Amount,
        ReceiptReference,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @OrderId,
        @Amount,
        @ReceiptReference,
        @CreatedBy
    );
END
