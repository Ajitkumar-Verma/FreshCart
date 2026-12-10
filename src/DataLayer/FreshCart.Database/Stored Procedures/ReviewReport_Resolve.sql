CREATE PROCEDURE dbo.ReviewReport_Resolve
(
    @ReportId UNIQUEIDENTIFIER,
    @Status TINYINT,
    @Resolution NVARCHAR (1000),
    @ReviewedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.ReviewReports
    SET    Status     = @Status,
           Resolution = @Resolution,
           ReviewedBy = @ReviewedBy,
           ReviewedOn = SYSUTCDATETIME(),
           UpdatedBy  = @ReviewedBy,
           UpdatedOn  = SYSUTCDATETIME()
    WHERE  Id = @ReportId
           AND IsDeleted = @IsDeleted
           AND Status = 0;
    IF @@ROWCOUNT = 0
        RETURN;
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
