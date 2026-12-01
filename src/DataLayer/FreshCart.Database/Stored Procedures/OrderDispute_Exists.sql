CREATE PROCEDURE dbo.OrderDispute_Exists
    @OrderId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(CASE WHEN EXISTS
    (
        SELECT 1
        FROM dbo.OrderDisputes
        WHERE OrderId = @OrderId
          AND RaisedByUserId = @UserId
          AND IsDeleted = 0
    ) THEN 1 ELSE 0 END AS BIT);
END;
