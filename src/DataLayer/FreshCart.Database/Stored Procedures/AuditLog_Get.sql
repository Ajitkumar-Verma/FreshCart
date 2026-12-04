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
           COALESCE(actor.DisplayName, N'Account unavailable') AS ActorName,
           COALESCE(product.Name, shop.Name, category.Name, branch.Name, variant.SKU, customerOrder.OrderNumber, affectedUser.DisplayName, auditLog.EntityName + N' record') AS EntityDisplayName,
           auditLog.Action,
           auditLog.EntityName,
           auditLog.EntityId,
           auditLog.Details,
           auditLog.CreatedOn
    FROM dbo.AuditLogs AS auditLog
    LEFT JOIN dbo.AspNetUsers AS actor ON actor.Id = auditLog.ActorUserId
    LEFT JOIN dbo.Products AS product ON product.Id = TRY_CONVERT(UNIQUEIDENTIFIER, auditLog.EntityId)
    LEFT JOIN dbo.Shops AS shop ON shop.Id = TRY_CONVERT(UNIQUEIDENTIFIER, auditLog.EntityId)
    LEFT JOIN dbo.Categories AS category ON category.Id = TRY_CONVERT(UNIQUEIDENTIFIER, auditLog.EntityId)
    LEFT JOIN dbo.ShopBranches AS branch ON branch.Id = TRY_CONVERT(UNIQUEIDENTIFIER, auditLog.EntityId)
    LEFT JOIN dbo.ProductVariants AS variant ON variant.Id = TRY_CONVERT(UNIQUEIDENTIFIER, auditLog.EntityId)
    LEFT JOIN dbo.Orders AS customerOrder ON customerOrder.Id = TRY_CONVERT(UNIQUEIDENTIFIER, auditLog.EntityId)
    LEFT JOIN dbo.AspNetUsers AS affectedUser ON affectedUser.Id = TRY_CONVERT(UNIQUEIDENTIFIER, auditLog.EntityId)
    WHERE auditLog.IsDeleted = 0
      AND (@ActorUserId IS NULL OR auditLog.ActorUserId = @ActorUserId)
      AND (@EntityName IS NULL OR auditLog.EntityName = @EntityName)
      AND (@Action IS NULL OR auditLog.Action = @Action)
      AND (@FromDate IS NULL OR auditLog.CreatedOn >= @FromDate)
      AND (@ToDate IS NULL OR auditLog.CreatedOn < DATEADD(DAY, 1, @ToDate))
    ORDER BY auditLog.CreatedOn DESC, auditLog.InternalId DESC;
END;
