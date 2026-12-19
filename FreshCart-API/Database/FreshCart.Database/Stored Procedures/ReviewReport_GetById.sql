CREATE PROCEDURE dbo.ReviewReport_GetById
(
    @ReportId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @IsDeleted AS BIT = 0;
    SELECT Id,
           ReviewId,
           ReporterUserId,
           Reason,
           Status,
           Resolution,
           CreatedOn,
           ReviewedOn
    FROM   dbo.ReviewReports
    WHERE  Id = @ReportId
           AND IsDeleted = @IsDeleted;
END
