CREATE PROCEDURE dbo.Report_GetOperations
    @ShopId UNIQUEIDENTIFIER = NULL,
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;
    WITH ShipmentCohort AS
    (
        SELECT shipment.Id, shipment.Status, shipment.CreatedOn, delivered.CompletedOn
        FROM dbo.ShopOrders shipment
        JOIN dbo.Orders purchase ON purchase.Id=shipment.OrderId AND purchase.IsDeleted=0
        OUTER APPLY(SELECT MIN(history.CreatedOn) CompletedOn FROM dbo.OrderStatusHistory history
            WHERE history.ShopOrderId=shipment.Id AND history.Status=5 AND history.IsDeleted=0) delivered
        WHERE shipment.IsDeleted=0 AND (@ShopId IS NULL OR shipment.ShopId=@ShopId)
          AND shipment.CreatedOn>=@FromDate AND shipment.CreatedOn<DATEADD(DAY,1,@ToDate)
    ), ProposalCohort AS
    (
        SELECT proposal.Status FROM dbo.SubstitutionProposals proposal
        JOIN dbo.ShopOrders shipment ON shipment.Id=proposal.ShopOrderId AND shipment.IsDeleted=0
        WHERE (@ShopId IS NULL OR shipment.ShopId=@ShopId)
          AND proposal.CreatedOn>=@FromDate AND proposal.CreatedOn<DATEADD(DAY,1,@ToDate)
    ), SupportCohort AS
    (
        SELECT support.Id,support.CreatedOn,reply.AnsweredOn FROM dbo.SupportCases support
        LEFT JOIN dbo.ShopOrders shipment ON shipment.Id=support.ShopOrderId
        OUTER APPLY(SELECT MIN(message.CreatedOn) AnsweredOn FROM dbo.SupportMessages message
            WHERE message.CaseId=support.Id AND message.IsDeleted=0 AND message.AuthorRole<>N'Customer'
              AND message.CreatedOn>=support.CreatedOn) reply
        WHERE support.IsDeleted=0 AND (@ShopId IS NULL OR shipment.ShopId=@ShopId)
          AND support.CreatedOn>=@FromDate AND support.CreatedOn<DATEADD(DAY,1,@ToDate)
    )
    SELECT (SELECT COUNT(*) FROM ShipmentCohort) Shipments,
           (SELECT COUNT(*) FROM ShipmentCohort WHERE Status=6) Cancelled,
           (SELECT COUNT(*) FROM ShipmentCohort WHERE Status=5) Delivered,
           (SELECT COUNT(*) FROM ShipmentCohort WHERE Status=5 AND CompletedOn>=CreatedOn) TimedDeliveries,
           (SELECT AVG(CONVERT(DECIMAL(18,2),DATEDIFF_BIG(SECOND,CreatedOn,CompletedOn))/60)
              FROM ShipmentCohort WHERE Status=5 AND CompletedOn>=CreatedOn) AverageFulfilmentMinutes,
           (SELECT COUNT(*) FROM ProposalCohort) Substitutions,
           (SELECT COUNT(*) FROM ProposalCohort WHERE Status=1) ApprovedSubstitutions,
           (SELECT COUNT(*) FROM SupportCohort) SupportCases,
           (SELECT COUNT(*) FROM SupportCohort WHERE AnsweredOn IS NOT NULL) AnsweredCases,
           (SELECT AVG(CONVERT(DECIMAL(18,2),DATEDIFF_BIG(SECOND,CreatedOn,AnsweredOn))/60)
              FROM SupportCohort WHERE AnsweredOn IS NOT NULL) AverageFirstResponseMinutes,
           (SELECT COUNT(*) FROM dbo.Inventory stock JOIN dbo.ShopBranches branch ON branch.Id=stock.ShopBranchId
              WHERE stock.IsDeleted=0 AND stock.QuantityOnHand=0 AND branch.IsDeleted=0 AND branch.IsActive=1
                AND (@ShopId IS NULL OR branch.ShopId=@ShopId)) CurrentStockouts;
END;
