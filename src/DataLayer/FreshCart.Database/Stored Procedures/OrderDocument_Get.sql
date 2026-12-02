CREATE PROCEDURE dbo.OrderDocument_Get
    @OrderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT SnapshotJson FROM dbo.OrderDocuments WHERE OrderId = @OrderId AND IsDeleted = 0;
END;

