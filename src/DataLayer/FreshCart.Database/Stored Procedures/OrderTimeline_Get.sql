CREATE PROCEDURE dbo.OrderTimeline_Get
    @OrderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT history.Id, history.ShopOrderId, history.Status, history.CustomerNote,
           history.CreatedOn, actor.DisplayName AS ChangedByDisplayName
    FROM dbo.OrderStatusHistory AS history
    INNER JOIN dbo.AspNetUsers AS actor ON actor.Id = history.ChangedByUserId
    WHERE history.OrderId = @OrderId AND history.IsDeleted = 0
    ORDER BY history.InternalId;
END;

