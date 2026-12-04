CREATE PROCEDURE dbo.Support_Status
    @CaseId UNIQUEIDENTIFIER, @Status TINYINT, @ActorUserId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.SupportCases
    SET    Status    = @Status,
           UpdatedBy = @ActorUserId,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  Id = @CaseId
           AND IsDeleted = 0;
END;
