CREATE PROCEDURE dbo.Loyalty_ShopCreate @ShopId UNIQUEIDENTIFIER,@Enabled BIT,@ActorUserId UNIQUEIDENTIFIER
AS
BEGIN
 SET NOCOUNT ON;
 INSERT dbo.ShopLoyaltyPrograms(Id,ShopId,Enabled,CreatedBy,UpdatedBy,UpdatedOn) VALUES(@ShopId,@ShopId,@Enabled,@ActorUserId,@ActorUserId,SYSUTCDATETIME());
END;
