CREATE PROCEDURE dbo.ReviewReport_Exists
(
    @ReviewId UNIQUEIDENTIFIER,
    @ReporterUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.ReviewReports
                                   WHERE  ReviewId = @ReviewId
                                          AND ReporterUserId = @ReporterUserId
                                          AND IsDeleted = @IsDeleted) THEN 1 ELSE 0 END AS BIT);
END
