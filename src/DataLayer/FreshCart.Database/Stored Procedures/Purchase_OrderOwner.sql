CREATE PROCEDURE dbo.Purchase_OrderOwner
    @OrderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT UserId
    FROM   dbo.Orders
    WHERE  Id = @OrderId
           AND IsDeleted = 0;
END;
