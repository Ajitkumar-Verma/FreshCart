CREATE VIEW dbo.OrderDocumentCurrent
AS
SELECT original.Id,original.OrderId,COALESCE(revision.SnapshotJson,original.SnapshotJson) AS SnapshotJson,original.IsDeleted
FROM dbo.OrderDocuments original
OUTER APPLY(SELECT TOP(1) currentRevision.SnapshotJson FROM dbo.OrderRevisions currentRevision
WHERE currentRevision.OrderId=original.OrderId ORDER BY currentRevision.RevisionNumber DESC) revision;
