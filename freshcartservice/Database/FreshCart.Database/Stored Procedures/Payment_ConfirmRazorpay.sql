CREATE PROCEDURE dbo.Payment_ConfirmRazorpay
(
    @OrderId UNIQUEIDENTIFIER,
    @PaymentId NVARCHAR (80),
    @PaidStatus TINYINT,
    @PendingStatus TINYINT,
    @RazorpayMethod TINYINT,
    @UpdatedBy UNIQUEIDENTIFIER,
    @CancelledStatus TINYINT=2,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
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

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
