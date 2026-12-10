CREATE PROCEDURE dbo.Refund_GetByOrder
    @OrderId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;
    SELECT   refund.Id,
             refund.PaymentId,
             payment.OrderId,
             refund.Amount,
             refund.Reason, refund.SourceKind,
             refund.Status,
             refund.GatewayReference,
             refund.CreatedOn
    FROM     dbo.Refunds AS refund
             INNER JOIN
             dbo.Payments AS payment
             ON payment.Id = refund.PaymentId
                AND payment.IsDeleted = 0
    WHERE    payment.OrderId = @OrderId
             AND refund.IsDeleted = 0
    ORDER BY refund.CreatedOn DESC, refund.InternalId DESC;
END;
