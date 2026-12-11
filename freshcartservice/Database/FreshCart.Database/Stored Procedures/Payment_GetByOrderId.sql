CREATE PROCEDURE dbo.Payment_GetByOrderId
(
    @OrderId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           OrderId,
           Method,
           Status,
           Amount,
           GatewayReference,
           COALESCE (GatewayOrderId, CASE WHEN Method = 1
                                               AND GatewayReference LIKE N'order[_]%' THEN GatewayReference END) AS GatewayOrderId,
           PaidAt
    FROM   dbo.Payments
    WHERE  OrderId = @OrderId
           AND IsDeleted = @IsDeleted;
END
