CREATE PROCEDURE dbo.OrderTimeline_Get
(
    @OrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   history.Id,
             history.ShopOrderId,
             history.Status,
             history.CustomerNote,
             history.CreatedOn,
             actor.DisplayName AS ChangedByDisplayName
    FROM     dbo.OrderStatusHistory AS history
             INNER JOIN
             dbo.Users AS actor
             ON actor.Id = history.ChangedByUserId
    WHERE    history.OrderId = @OrderId
             AND history.IsDeleted = @IsDeleted
    ORDER BY history.InternalId;
END
