CREATE PROCEDURE dbo.Payment_RevisePendingCash @OrderId UNIQUEIDENTIFIER,@Amount DECIMAL(12,2),@UpdatedBy UNIQUEIDENTIFIER
AS
BEGIN
 SET NOCOUNT ON;
 UPDATE dbo.Payments SET Amount=@Amount,UpdatedBy=@UpdatedBy,UpdatedOn=SYSUTCDATETIME()
 WHERE OrderId=@OrderId AND Method=0 AND Status=0 AND PaidAt IS NULL AND IsDeleted=0;
END;
