CREATE PROCEDURE dbo.Payment_ConfirmCash
(
    @OrderId UNIQUEIDENTIFIER,
    @ReceiptReference NVARCHAR (200),
    @CashOnDeliveryMethod TINYINT,
    @PaidStatus TINYINT,
    @PendingStatus TINYINT,
    @UpdatedBy UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Payments
    SET    Status           = @PaidStatus,
           GatewayReference = @ReceiptReference,
           PaidAt           = SYSUTCDATETIME(),
           UpdatedBy        = @UpdatedBy,
           UpdatedOn        = SYSUTCDATETIME()
    WHERE  OrderId = @OrderId
           AND Method = @CashOnDeliveryMethod
           AND Status = @PendingStatus
           AND IsDeleted = @IsDeleted;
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
           AND Method = @CashOnDeliveryMethod
           AND Status = @PaidStatus
           AND IsDeleted = @IsDeleted;
END
