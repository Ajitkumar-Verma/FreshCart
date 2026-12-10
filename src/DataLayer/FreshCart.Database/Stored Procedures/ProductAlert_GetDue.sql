CREATE PROCEDURE dbo.ProductAlert_GetDue @Now DATETIME2(7)
AS
BEGIN
 SET NOCOUNT ON;
 SELECT TOP(1) alert.*,state.ProductId,state.ProductName,state.UnitName,state.UnitQuantity,state.CurrentPrice,state.CurrencyCode,state.IsPublic,state.IsAvailable
 FROM dbo.ProductAlerts alert WITH(UPDLOCK,HOLDLOCK) JOIN dbo.ProductAlertState state ON state.ProductVariantId=alert.ProductVariantId
 JOIN dbo.AspNetUsers account ON account.Id=alert.UserId AND account.IsDeleted=0
 WHERE alert.NextCheckOn<=@Now ORDER BY alert.NextCheckOn,alert.Id;
END;
