CREATE PROCEDURE dbo.Report_GetOperations
(
    @ShopId UNIQUEIDENTIFIER=NULL,
    @FromDate DATE,
    @ToDate DATE
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    WITH   ShipmentCohort
    AS     (SELECT shipment.Id,
                   shipment.Status,
                   shipment.CreatedOn,
                   delivered.CompletedOn
            FROM   dbo.ShopOrders AS shipment
                   INNER JOIN
                   dbo.Orders AS purchase
                   ON purchase.Id = shipment.OrderId
                      AND purchase.IsDeleted = @IsDeleted OUTER APPLY (SELECT MIN(history.CreatedOn) AS CompletedOn
                                                              FROM   dbo.OrderStatusHistory AS history
                                                              WHERE  history.ShopOrderId = shipment.Id
                                                                     AND history.Status = 5
                                                                     AND history.IsDeleted = @IsDeleted) AS delivered
            WHERE  shipment.IsDeleted = @IsDeleted
                   AND (@ShopId IS NULL
                        OR shipment.ShopId = @ShopId)
                   AND shipment.CreatedOn >= @FromDate
                   AND shipment.CreatedOn < DATEADD(DAY, 1, @ToDate)),
           ProposalCohort
    AS     (SELECT proposal.Status
            FROM   dbo.SubstitutionProposals AS proposal
                   INNER JOIN
                   dbo.ShopOrders AS shipment
                   ON shipment.Id = proposal.ShopOrderId
                      AND shipment.IsDeleted = @IsDeleted
            WHERE  (@ShopId IS NULL
                    OR shipment.ShopId = @ShopId)
                   AND proposal.CreatedOn >= @FromDate
                   AND proposal.CreatedOn < DATEADD(DAY, 1, @ToDate)),
           SupportCohort
    AS     (SELECT support.Id,
                   support.CreatedOn,
                   reply.AnsweredOn
            FROM   dbo.SupportCases AS support
                   LEFT OUTER JOIN
                   dbo.ShopOrders AS shipment
                   ON shipment.Id = support.ShopOrderId OUTER APPLY (SELECT MIN(message.CreatedOn) AS AnsweredOn
                                                                     FROM   dbo.SupportMessages AS message
                                                                     WHERE  message.CaseId = support.Id
                                                                            AND message.IsDeleted = @IsDeleted
                                                                            AND message.AuthorRole <> N'Customer'
                                                                            AND message.CreatedOn >= support.CreatedOn) AS reply
            WHERE  support.IsDeleted = @IsDeleted
                   AND (@ShopId IS NULL
                        OR shipment.ShopId = @ShopId)
                   AND support.CreatedOn >= @FromDate
                   AND support.CreatedOn < DATEADD(DAY, 1, @ToDate))
    SELECT (SELECT COUNT(*)
            FROM   ShipmentCohort) AS Shipments,
           (SELECT COUNT(*)
            FROM   ShipmentCohort
            WHERE  Status = 6) AS Cancelled,
           (SELECT COUNT(*)
            FROM   ShipmentCohort
            WHERE  Status = 5) AS Delivered,
           (SELECT COUNT(*)
            FROM   ShipmentCohort
            WHERE  Status = 5
                   AND CompletedOn >= CreatedOn) AS TimedDeliveries,
           (SELECT AVG(CONVERT (DECIMAL (18, 2), DATEDIFF_BIG(SECOND, CreatedOn, CompletedOn)) / 60)
            FROM   ShipmentCohort
            WHERE  Status = 5
                   AND CompletedOn >= CreatedOn) AS AverageFulfilmentMinutes,
           (SELECT COUNT(*)
            FROM   ProposalCohort) AS Substitutions,
           (SELECT COUNT(*)
            FROM   ProposalCohort
            WHERE  Status = 1) AS ApprovedSubstitutions,
           (SELECT COUNT(*)
            FROM   SupportCohort) AS SupportCases,
           (SELECT COUNT(*)
            FROM   SupportCohort
            WHERE  AnsweredOn IS NOT NULL) AS AnsweredCases,
           (SELECT AVG(CONVERT (DECIMAL (18, 2), DATEDIFF_BIG(SECOND, CreatedOn, AnsweredOn)) / 60)
            FROM   SupportCohort
            WHERE  AnsweredOn IS NOT NULL) AS AverageFirstResponseMinutes,
           (SELECT COUNT(*)
            FROM   dbo.Inventory AS stock
                   INNER JOIN
                   dbo.ShopBranches AS branch
                   ON branch.Id = stock.ShopBranchId
            WHERE  stock.IsDeleted = @IsDeleted
                   AND stock.QuantityOnHand = 0
                   AND branch.IsDeleted = @IsDeleted
                   AND branch.IsActive = 1
                   AND (@ShopId IS NULL
                        OR branch.ShopId = @ShopId)) AS CurrentStockouts;
END
