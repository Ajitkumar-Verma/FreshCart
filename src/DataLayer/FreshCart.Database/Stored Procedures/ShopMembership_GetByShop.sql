CREATE PROCEDURE dbo.ShopMembership_GetByShop
    @ShopId UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT membership.Id, membership.ShopId, membership.UserId, membership.RoleName, membership.IsActive,
           COALESCE(NULLIF(account.DisplayName, N''), account.Email, N'') AS UserDisplayName,
           COALESCE((SELECT STRING_AGG(role.Name, N', ') FROM dbo.AspNetUserRoles AS assignment INNER JOIN dbo.AspNetRoles AS role ON role.Id = assignment.RoleId AND role.IsDeleted = 0 WHERE assignment.UserId = account.Id AND assignment.IsDeleted = 0), N'') AS ApplicationRoles,
           CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.AspNetUserRoles AS assignment INNER JOIN dbo.AspNetRoles AS role ON role.Id = assignment.RoleId AND role.IsDeleted = 0 WHERE assignment.UserId = account.Id AND assignment.IsDeleted = 0 AND role.NormalizedName IN (N'SHOPOWNER', N'SHOPSTAFF', N'PLATFORMADMIN')) THEN 1 ELSE 0 END AS BIT) AS CanUseShopDesk,
           COALESCE(account.Email, N'') AS UserEmail
    FROM dbo.ShopMemberships AS membership
    INNER JOIN dbo.AspNetUsers AS account ON account.Id = membership.UserId
    WHERE membership.ShopId = @ShopId
      AND membership.IsActive = 1
      AND membership.IsDeleted = 0
    ORDER BY membership.CreatedOn;
END;
