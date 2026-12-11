CREATE PROCEDURE dbo.OrderDocument_Get
(
    @OrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   TOP (1) SnapshotJson
    FROM     (SELECT SnapshotJson,
                     RevisionNumber
              FROM   dbo.OrderRevisions
              WHERE  OrderId = @OrderId
              UNION ALL
              SELECT SnapshotJson,
                     0
              FROM   dbo.OrderDocuments
              WHERE  OrderId = @OrderId
                     AND IsDeleted = @IsDeleted) AS versions
    ORDER BY RevisionNumber DESC;
END
