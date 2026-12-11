CREATE PROCEDURE dbo.ReviewReport_Resolve
(
    @ReportId UNIQUEIDENTIFIER,
    @Status TINYINT,
    @Resolution NVARCHAR (1000),
    @ReviewedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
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

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
