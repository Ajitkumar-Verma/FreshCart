CREATE PROCEDURE dbo.Payment_ConfirmCash
(
    @OrderId UNIQUEIDENTIFIER,
    @ReceiptReference NVARCHAR (200),
    @CashOnDeliveryMethod TINYINT,
    @PaidStatus TINYINT,
    @PendingStatus TINYINT,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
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

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
