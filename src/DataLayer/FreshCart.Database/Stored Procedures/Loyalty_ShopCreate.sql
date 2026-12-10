CREATE PROCEDURE dbo.Loyalty_ShopCreate
(
    @Id UNIQUEIDENTIFIER,
    @ShopId UNIQUEIDENTIFIER,
    @Enabled BIT,
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.ShopLoyaltyPrograms
    (
        Id,
        ShopId,
        Enabled,
        CreatedBy,
        UpdatedBy,
        UpdatedOn
    )
    VALUES
    (
        @Id,
        @ShopId,
        @Enabled,
        @ActorUserId,
        @ActorUserId,
        SYSUTCDATETIME()
    );
END
