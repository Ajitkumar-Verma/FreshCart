CREATE PROCEDURE dbo.OrderRevision_Create
(
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @RevisionNumber INT,
    @SnapshotJson NVARCHAR (MAX),
    @CreatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT  dbo.OrderRevisions
    (
        Id,
        OrderId,
        RevisionNumber,
        SnapshotJson,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @OrderId,
        @RevisionNumber,
        @SnapshotJson,
        @CreatedBy
    );
END
