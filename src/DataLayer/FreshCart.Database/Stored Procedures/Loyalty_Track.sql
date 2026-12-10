CREATE PROCEDURE dbo.Loyalty_Track @OrderId UNIQUEIDENTIFIER
AS
BEGIN
 SET NOCOUNT ON;
 INSERT dbo.LoyaltyOrderChecks(Id,OrderId) VALUES(@OrderId,@OrderId);
END;
