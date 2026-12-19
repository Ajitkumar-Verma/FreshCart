CREATE PROCEDURE dbo.Support_Status
(
    @CaseId UNIQUEIDENTIFIER,
    @Status TINYINT,
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.SupportCases
    SET    Status    = @Status,
           UpdatedBy = @ActorUserId,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @CaseId
           AND IsDeleted = @IsDeleted;
END
