CREATE PROCEDURE dbo.Payment_ConfirmRazorpay
    @OrderId UNIQUEIDENTIFIER,
    @PaymentId NVARCHAR(80),
    @PaidStatus TINYINT,
    @PendingStatus TINYINT,
    @RazorpayMethod TINYINT,
    @UpdatedBy UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Payments
    SET Status = @PaidStatus,
        GatewayReference = @PaymentId,
        PaidAt = SYSUTCDATETIME(),
        UpdatedBy = @UpdatedBy,
        UpdatedOn = SYSUTCDATETIME()
    WHERE OrderId = @OrderId
      AND Method = @RazorpayMethod
      AND Status = @PendingStatus
      AND IsDeleted = 0
      AND EXISTS
      (
          SELECT 1 FROM dbo.Orders
          WHERE Id = @OrderId AND IsDeleted = 0 AND PaymentStatus = @PendingStatus
      );

    IF @@ROWCOUNT = 0 RETURN;

    SELECT Id, OrderId, Method, Status, Amount, GatewayReference, PaidAt
    FROM dbo.Payments
    WHERE OrderId = @OrderId AND Method = @RazorpayMethod AND IsDeleted = 0;
END;
