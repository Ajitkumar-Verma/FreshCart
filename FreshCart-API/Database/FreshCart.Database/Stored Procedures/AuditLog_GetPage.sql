CREATE PROCEDURE dbo.AuditLog_GetPage
(
    @Query NVARCHAR (160),
    @ActorUserId UNIQUEIDENTIFIER = NULL,
    @EntityName NVARCHAR (120) = NULL,
    @Action NVARCHAR (120) = NULL,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL,
    @Skip INT,
    @Take INT,
    @SortBy NVARCHAR (40),
    @SortDescending BIT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;
    DECLARE @Ascending BIT = 0;
    DECLARE @Descending BIT = 1;

    WITH Filtered
    AS (SELECT auditLog.Id,
               auditLog.InternalId,
               auditLog.ActorUserId,
               auditLog.Action,
               auditLog.EntityName,
               auditLog.EntityId,
               auditLog.CreatedOn
        FROM   dbo.AuditLogs AS auditLog
        WHERE  auditLog.IsDeleted = @IsDeleted
               AND (@ActorUserId IS NULL
                    OR auditLog.ActorUserId = @ActorUserId)
               AND (@EntityName IS NULL
                    OR auditLog.EntityName = @EntityName)
               AND (@Action IS NULL
                    OR auditLog.Action = @Action)
               AND (@FromDate IS NULL
                    OR auditLog.CreatedOn >= @FromDate)
               AND (@ToDate IS NULL
                    OR auditLog.CreatedOn < DATEADD(DAY, 1, @ToDate))),
    Described
    AS (SELECT auditLog.Id,
               auditLog.InternalId,
               auditLog.ActorUserId,
               COALESCE (actor.DisplayName, N'Account unavailable') AS ActorName,
               COALESCE (product.Name, shop.Name, category.Name, branch.Name, variant.SKU, customerOrder.OrderNumber, affectedUser.DisplayName, auditLog.EntityName + N' record') AS EntityDisplayName,
               auditLog.Action,
               auditLog.EntityName,
               auditLog.EntityId,
               auditLog.CreatedOn
        FROM   Filtered AS auditLog
               LEFT OUTER JOIN
               dbo.Users AS actor
               ON actor.Id = auditLog.ActorUserId
               LEFT OUTER JOIN
               dbo.Products AS product
               ON product.Id = TRY_CONVERT (UNIQUEIDENTIFIER, auditLog.EntityId)
               LEFT OUTER JOIN
               dbo.Shops AS shop
               ON shop.Id = TRY_CONVERT (UNIQUEIDENTIFIER, auditLog.EntityId)
               LEFT OUTER JOIN
               dbo.Categories AS category
               ON category.Id = TRY_CONVERT (UNIQUEIDENTIFIER, auditLog.EntityId)
               LEFT OUTER JOIN
               dbo.ShopBranches AS branch
               ON branch.Id = TRY_CONVERT (UNIQUEIDENTIFIER, auditLog.EntityId)
               LEFT OUTER JOIN
               dbo.ProductVariants AS variant
               ON variant.Id = TRY_CONVERT (UNIQUEIDENTIFIER, auditLog.EntityId)
               LEFT OUTER JOIN
               dbo.Orders AS customerOrder
               ON customerOrder.Id = TRY_CONVERT (UNIQUEIDENTIFIER, auditLog.EntityId)
               LEFT OUTER JOIN
               dbo.Users AS affectedUser
               ON affectedUser.Id = TRY_CONVERT (UNIQUEIDENTIFIER, auditLog.EntityId)),
    Matched
    AS (SELECT Id,
               InternalId,
               ActorUserId,
               ActorName,
               EntityDisplayName,
               Action,
               EntityName,
               EntityId,
               CreatedOn
        FROM   Described
        WHERE  @Query = N''
               OR CHARINDEX(@Query, EntityDisplayName) > 0
               OR CHARINDEX(@Query, ActorName) > 0
               OR CHARINDEX(@Query, Action) > 0
               OR CHARINDEX(@Query, EntityName) > 0),
    Paged
    AS (SELECT Id,
               InternalId,
               ActorUserId,
               ActorName,
               EntityDisplayName,
               Action,
               EntityName,
               EntityId,
               CreatedOn,
               COUNT(*) OVER () AS TotalCount
        FROM   Matched
        ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'record' THEN EntityDisplayName WHEN N'actor' THEN ActorName WHEN N'action' THEN Action END END ASC,
                 CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'record' THEN EntityDisplayName WHEN N'actor' THEN ActorName WHEN N'action' THEN Action END END DESC,
                 CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'date' THEN CreatedOn END END ASC,
                 CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'date' THEN CreatedOn END END DESC,
                 InternalId DESC
        OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY)
    SELECT   page.Id,
             page.ActorUserId,
             page.ActorName,
             page.EntityDisplayName,
             page.Action,
             page.EntityName,
             page.EntityId,
             auditLog.Details,
             page.CreatedOn,
             page.TotalCount
    FROM     Paged AS page
             INNER JOIN
             dbo.AuditLogs AS auditLog
             ON auditLog.Id = page.Id
    ORDER BY CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'record' THEN page.EntityDisplayName WHEN N'actor' THEN page.ActorName WHEN N'action' THEN page.Action END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'record' THEN page.EntityDisplayName WHEN N'actor' THEN page.ActorName WHEN N'action' THEN page.Action END END DESC,
             CASE WHEN @SortDescending = @Ascending THEN CASE @SortBy WHEN N'date' THEN page.CreatedOn END END ASC,
             CASE WHEN @SortDescending = @Descending THEN CASE @SortBy WHEN N'date' THEN page.CreatedOn END END DESC,
             page.InternalId DESC
    -- The record-name lookups are single-row key seeks; hash joins would ask for a memory grant far larger than the data needs.
    OPTION (LOOP JOIN);
END
