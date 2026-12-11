CREATE PROCEDURE dbo.ReviewReport_Create
(
    @Id UNIQUEIDENTIFIER,
    @ReviewId UNIQUEIDENTIFIER,
    @ReporterUserId UNIQUEIDENTIFIER,
    @Reason NVARCHAR (500),
    @CreatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    INSERT  INTO dbo.ReviewReports (Id, ReviewId, ReporterUserId, Reason, CreatedBy)
    VALUES                        (@Id, @ReviewId, @ReporterUserId, @Reason, @CreatedBy);

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
