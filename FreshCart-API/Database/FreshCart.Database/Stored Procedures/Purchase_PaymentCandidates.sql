CREATE PROCEDURE dbo.Purchase_PaymentCandidates
(
    @Take INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   TOP (@Take) Id,
                         OrderId,
                         Method,
                         Status,
                         Amount,
                         GatewayReference,
                         COALESCE (GatewayOrderId, GatewayReference) AS GatewayOrderId,
                         PaidAt
    FROM     dbo.Payments
    WHERE    Method = 1
             AND Status = 0
             AND IsDeleted = @IsDeleted
             AND (LastReconciledAt IS NULL
                  OR LastReconciledAt < DATEADD(MINUTE, -2, SYSUTCDATETIME()))
    ORDER BY COALESCE (LastReconciledAt, CreatedOn), InternalId;
END
