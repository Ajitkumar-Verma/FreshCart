CREATE PROCEDURE dbo.DeliveryZone_GetByBranch
(
    @ShopBranchId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             ShopBranchId,
             Name,
             PostalCode,
             DeliveryFee,
             MinimumOrder,
             IsActive
    FROM     dbo.DeliveryZones
    WHERE    ShopBranchId = @ShopBranchId
             AND IsDeleted = @IsDeleted
    ORDER BY PostalCode, Name;
END
