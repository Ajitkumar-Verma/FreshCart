CREATE PROCEDURE dbo.OrderBalanceReceipt_Total
(
    @OrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT ISNULL(SUM(Amount), 0)
    FROM   dbo.OrderBalanceReceipts
    WHERE  OrderId = @OrderId;
END
