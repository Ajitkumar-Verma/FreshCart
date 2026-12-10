CREATE PROCEDURE dbo.ReviewReport_GetPending
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             ReviewId,
             ReporterUserId,
             Reason,
             Status,
             Resolution,
             CreatedOn,
             ReviewedOn
    FROM     dbo.ReviewReports
    WHERE    IsDeleted = @IsDeleted
             AND Status = 0
    ORDER BY CreatedOn;
END
