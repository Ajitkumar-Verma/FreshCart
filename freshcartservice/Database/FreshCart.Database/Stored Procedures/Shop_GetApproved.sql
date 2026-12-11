CREATE PROCEDURE dbo.Shop_GetApproved
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   Id,
             Name,
             Slug,
             Description,
             OwnerUserId,
             Status,
             PlatformFeePercent
    FROM     dbo.Shops
    WHERE    Status = 1
             AND IsDeleted = @IsDeleted
    ORDER BY Name;
END
