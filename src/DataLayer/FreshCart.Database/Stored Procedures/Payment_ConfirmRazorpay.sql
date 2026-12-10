CREATE PROCEDURE dbo.Payment_ConfirmRazorpay
(
    @OrderId UNIQUEIDENTIFIER,
    @PaymentId NVARCHAR (80),
    @PaidStatus TINYINT,
    @PendingStatus TINYINT,
    @RazorpayMethod TINYINT,
    @UpdatedBy UNIQUEIDENTIFIER,
    @CancelledStatus TINYINT=2
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.Payments
    SET    Status           = @PaidStatus,
           GatewayReference = @PaymentId,
           PaidAt           = SYSUTCDATETIME(),
           UpdatedBy        = @UpdatedBy,
           UpdatedOn        = SYSUTCDATETIME()
    WHERE  OrderId = @OrderId
           AND Method = @RazorpayMethod
           AND Status IN (@PendingStatus, @CancelledStatus)
           AND IsDeleted = @IsDeleted
           AND EXISTS (SELECT 1
                       FROM   dbo.Orders
                       WHERE  Id = @OrderId
                              AND IsDeleted = @IsDeleted
                              AND PaymentStatus IN (@PendingStatus, @CancelledStatus));
    IF @@ROWCOUNT = 0
        RETURN;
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
           AND Method = @RazorpayMethod
           AND IsDeleted = @IsDeleted;
END
