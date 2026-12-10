CREATE PROCEDURE dbo.Order_ReviseTotals
 @OrderId UNIQUEIDENTIFIER,@Subtotal DECIMAL(12,2),@DiscountAmount DECIMAL(12,2),@GrandTotal DECIMAL(12,2),@UpdatedBy UNIQUEIDENTIFIER
AS
BEGIN
 SET NOCOUNT ON;
 UPDATE dbo.Orders SET Subtotal=@Subtotal,DiscountAmount=@DiscountAmount,GrandTotal=@GrandTotal,UpdatedBy=@UpdatedBy,UpdatedOn=SYSUTCDATETIME()
 WHERE Id=@OrderId AND IsDeleted=0;
END;
