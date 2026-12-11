CREATE PROCEDURE dbo.Order_SetPaymentStatus
(
    @OrderId UNIQUEIDENTIFIER,
    @Status TINYINT,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.Orders
    SET    PaymentStatus = @Status,
           UpdatedBy     = @UpdatedBy,
           UpdatedOn     = SYSUTCDATETIME()
    WHERE  Id = @OrderId
           AND IsDeleted = @IsDeleted;
    SET @Succeeded = CAST (CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END AS BIT);
END
