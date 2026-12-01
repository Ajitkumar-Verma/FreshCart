CREATE PROCEDURE dbo.ReviewReport_GetPending
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, ReviewId, ReporterUserId, Reason, Status, Resolution, CreatedOn, ReviewedOn
    FROM dbo.ReviewReports
    WHERE IsDeleted = 0
      AND Status = 0
    ORDER BY CreatedOn;
END;
