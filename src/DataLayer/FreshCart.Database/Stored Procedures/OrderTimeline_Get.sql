CREATE PROCEDURE dbo.OrderTimeline_Get
    @OrderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, ShopOrderId, Status, CreatedOn
    FROM dbo.OrderStatusHistory
    WHERE OrderId = @OrderId AND IsDeleted = 0
    ORDER BY InternalId;
END;

