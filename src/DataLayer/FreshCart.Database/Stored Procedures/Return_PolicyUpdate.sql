CREATE PROCEDURE dbo.Return_PolicyUpdate
    @ShopId UNIQUEIDENTIFIER, @PolicyJson NVARCHAR (MAX), @ActorUserId UNIQUEIDENTIFIER
AS
BEGIN
    UPDATE dbo.ReturnPolicies
    SET    PolicyJson = @PolicyJson,
           UpdatedBy  = @ActorUserId,
           UpdatedOn  = SYSUTCDATETIME()
    WHERE  ShopId = @ShopId
           AND IsDeleted = 0;
END;
