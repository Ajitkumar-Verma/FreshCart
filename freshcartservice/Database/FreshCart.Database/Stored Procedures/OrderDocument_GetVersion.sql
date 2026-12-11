CREATE PROCEDURE dbo.OrderDocument_GetVersion
(
    @OrderId UNIQUEIDENTIFIER,
    @RevisionNumber INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT SnapshotJson
    FROM   dbo.OrderDocuments
    WHERE  OrderId = @OrderId
           AND IsDeleted = @IsDeleted
           AND @RevisionNumber = 0
    UNION ALL
    SELECT SnapshotJson
    FROM   dbo.OrderRevisions
    WHERE  OrderId = @OrderId
           AND RevisionNumber = @RevisionNumber;
END
