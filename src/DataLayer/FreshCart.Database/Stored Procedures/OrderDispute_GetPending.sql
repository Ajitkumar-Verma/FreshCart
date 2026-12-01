CREATE PROCEDURE dbo.OrderDispute_GetPending
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, OrderId, RaisedByUserId, Reason, Status, Resolution, CreatedOn, ResolvedOn
    FROM dbo.OrderDisputes
    WHERE IsDeleted = 0
      AND Status IN (0, 1)
    ORDER BY CreatedOn;
END;
