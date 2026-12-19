CREATE PROCEDURE dbo.Refund_Settle
(
    @RefundId UNIQUEIDENTIFIER,
    @Status TINYINT,
    @PendingStatus TINYINT,
    @GatewayReference NVARCHAR (200)=NULL,
    @UpdatedBy UNIQUEIDENTIFIER,
    @Succeeded BIT = 0 OUTPUT
)
AS
BEGIN
    SET NOCOUNT ON;

    SET @Succeeded = 0;
    DECLARE @IsDeleted AS BIT = 0;
    UPDATE dbo.Refunds
    SET    Status           = @Status,
           GatewayReference = @GatewayReference,
           UpdatedBy        = @UpdatedBy,
           UpdatedOn        = SYSUTCDATETIME()
    WHERE  Id = @RefundId
           AND Status = @PendingStatus
           AND IsDeleted = @IsDeleted;

    SET @Succeeded = CONVERT (BIT, CASE WHEN @@ROWCOUNT > 0 THEN 1 ELSE 0 END);
END
