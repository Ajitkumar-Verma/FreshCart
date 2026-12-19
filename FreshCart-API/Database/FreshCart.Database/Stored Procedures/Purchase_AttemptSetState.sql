CREATE PROCEDURE dbo.Purchase_AttemptSetState
(
    @Id UNIQUEIDENTIFIER,
    @LeaseId UNIQUEIDENTIFIER,
    @State TINYINT,
    @GatewayOrderId NVARCHAR (80)=NULL
)
AS
BEGIN
    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.CheckoutAttempts
    SET    State          = @State,
           GatewayOrderId = COALESCE (@GatewayOrderId, GatewayOrderId),
           UpdatedOn      = SYSUTCDATETIME()
    WHERE  Id = @Id
           AND LeaseId = @LeaseId
           AND IsDeleted = @IsDeleted;
END
