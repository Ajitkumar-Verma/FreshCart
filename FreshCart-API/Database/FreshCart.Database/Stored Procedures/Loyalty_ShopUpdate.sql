CREATE PROCEDURE dbo.Loyalty_ShopUpdate
(
    @ShopId UNIQUEIDENTIFIER,
    @Enabled BIT,
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ShopLoyaltyPrograms
    SET    Enabled   = @Enabled,
           UpdatedBy = @ActorUserId,
           UpdatedOn = SYSUTCDATETIME()
    WHERE  ShopId = @ShopId;
END
