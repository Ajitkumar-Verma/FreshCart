CREATE PROCEDURE dbo.ShopMembership_GetByShop
    @ShopId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT membership.Id, membership.ShopId, membership.UserId, membership.RoleName, membership.IsActive,
           COALESCE(NULLIF(account.DisplayName, N''), account.Email, N'') AS UserDisplayName,
           COALESCE(account.Email, N'') AS UserEmail
    FROM dbo.ShopMemberships AS membership
    INNER JOIN dbo.AspNetUsers AS account ON account.Id = membership.UserId
    WHERE membership.ShopId = @ShopId
      AND membership.IsActive = 1
      AND membership.IsDeleted = 0
    ORDER BY membership.CreatedOn;
END;
