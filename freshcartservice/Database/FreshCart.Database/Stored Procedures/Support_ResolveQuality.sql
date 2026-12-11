CREATE PROCEDURE dbo.Support_ResolveQuality
(
    @CaseId UNIQUEIDENTIFIER,
    @Resolution TINYINT,
    @Note NVARCHAR (1000),
    @Status TINYINT,
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.SupportCases
    SET    Resolution     = @Resolution,
           ResolutionNote = @Note,
           Status         = @Status,
           ResolvedOn     = CASE WHEN @Status = 1 THEN SYSUTCDATETIME() END,
           UpdatedBy      = @ActorUserId,
           UpdatedOn      = SYSUTCDATETIME()
    WHERE  Id = @CaseId
           AND IssueType IS NOT NULL
           AND IsDeleted = @IsDeleted;
END
