CREATE PROCEDURE dbo.ShopBranch_GetPublic
(
    @ShopId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   branch.Id,
             branch.ShopId,
             branch.Name,
             branch.AddressLine,
             branch.City,
             branch.PostalCode,
             branch.Latitude,
             branch.Longitude,
             branch.IsActive
    FROM     dbo.ShopBranches AS branch
             INNER JOIN
             dbo.Shops AS shop
             ON shop.Id = branch.ShopId
                AND shop.Status = 1
                AND shop.IsDeleted = @IsDeleted
    WHERE    branch.ShopId = @ShopId
             AND branch.IsActive = 1
             AND branch.IsDeleted = @IsDeleted
    ORDER BY branch.Name;
END
