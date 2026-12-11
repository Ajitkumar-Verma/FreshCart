CREATE PROCEDURE dbo.OrderDocument_Create
(
    @Id UNIQUEIDENTIFIER,
    @OrderId UNIQUEIDENTIFIER,
    @SnapshotJson NVARCHAR (MAX),
    @CreatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.OrderDocuments
    (
        Id,
        OrderId,
        SnapshotJson,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @OrderId,
        @SnapshotJson,
        @CreatedBy
    );
END
