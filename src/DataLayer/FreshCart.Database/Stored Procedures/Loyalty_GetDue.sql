CREATE PROCEDURE dbo.Loyalty_GetDue @Now DATETIME2(7),@UserId UNIQUEIDENTIFIER=NULL
AS
BEGIN
 SET NOCOUNT ON;
 SELECT TOP(100) checkState.OrderId FROM dbo.LoyaltyOrderChecks checkState
 JOIN dbo.Orders purchase ON purchase.Id=checkState.OrderId
 WHERE purchase.IsDeleted=0 AND checkState.NextCheckOn<=@Now AND (@UserId IS NULL OR purchase.UserId=@UserId)
 ORDER BY checkState.NextCheckOn,checkState.OrderId;
END;
