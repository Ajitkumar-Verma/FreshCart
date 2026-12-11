CREATE PROCEDURE dbo.Return_PolicyUpdate
(
    @ShopId UNIQUEIDENTIFIER,
    @PolicyJson NVARCHAR (MAX),
    @ActorUserId UNIQUEIDENTIFIER
)
AS
BEGIN
    DECLARE @IsDeleted BIT = 0;

    UPDATE dbo.ReturnPolicies
    SET    PolicyJson = @PolicyJson,
           UpdatedBy  = @ActorUserId,
           UpdatedOn  = SYSUTCDATETIME()
    WHERE  ShopId = @ShopId
           AND IsDeleted = @IsDeleted;
END
