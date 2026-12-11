CREATE PROCEDURE dbo.ShopBranch_GetById
(
    @ShopId UNIQUEIDENTIFIER,
    @BranchId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT Id,
           ShopId,
           Name,
           AddressLine,
           City,
           PostalCode,
           Latitude,
           Longitude,
           IsActive
    FROM   dbo.ShopBranches
    WHERE  Id = @BranchId
           AND ShopId = @ShopId
           AND IsDeleted = @IsDeleted;
END
