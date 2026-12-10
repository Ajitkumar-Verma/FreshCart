CREATE PROCEDURE dbo.ReviewReport_Create
(
    @Id UNIQUEIDENTIFIER,
    @ReviewId UNIQUEIDENTIFIER,
    @ReporterUserId UNIQUEIDENTIFIER,
    @Reason NVARCHAR (500),
    @CreatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.ReviewReports
    (
        Id,
        ReviewId,
        ReporterUserId,
        Reason,
        CreatedBy
    )
    VALUES
    (
        @Id,
        @ReviewId,
        @ReporterUserId,
        @Reason,
        @CreatedBy
    );
    SELECT Id,
           ReviewId,
           ReporterUserId,
           Reason,
           Status,
           Resolution,
           CreatedOn,
           ReviewedOn
    FROM   dbo.ReviewReports
    WHERE  Id = @Id;
END
