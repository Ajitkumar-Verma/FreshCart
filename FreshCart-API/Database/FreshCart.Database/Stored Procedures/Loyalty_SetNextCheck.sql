CREATE PROCEDURE dbo.Loyalty_SetNextCheck
(
    @OrderId UNIQUEIDENTIFIER,
    @NextCheckOn DATETIME2 (7)
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.LoyaltyOrderChecks
    SET    NextCheckOn = @NextCheckOn,
           UpdatedOn   = SYSUTCDATETIME()
    WHERE  OrderId = @OrderId;
END
