CREATE PROCEDURE dbo.AuditLog_Get
    @ActorUserId UNIQUEIDENTIFIER = NULL,
    @EntityName NVARCHAR(120) = NULL,
    @Action NVARCHAR(120) = NULL,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL,
    @Take INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@Take)
           auditLog.Id,
           auditLog.ActorUserId,
           auditLog.Action,
           auditLog.EntityName,
           auditLog.EntityId,
           auditLog.Details,
           auditLog.CreatedOn
    FROM dbo.AuditLogs AS auditLog
    WHERE auditLog.IsDeleted = 0
      AND (@ActorUserId IS NULL OR auditLog.ActorUserId = @ActorUserId)
      AND (@EntityName IS NULL OR auditLog.EntityName = @EntityName)
      AND (@Action IS NULL OR auditLog.Action = @Action)
      AND (@FromDate IS NULL OR auditLog.CreatedOn >= @FromDate)
      AND (@ToDate IS NULL OR auditLog.CreatedOn < DATEADD(DAY, 1, @ToDate))
    ORDER BY auditLog.CreatedOn DESC, auditLog.InternalId DESC;
END;
