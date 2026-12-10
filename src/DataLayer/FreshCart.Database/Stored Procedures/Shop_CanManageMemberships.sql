CREATE PROCEDURE dbo.Shop_CanManageMemberships
(
    @ShopId UNIQUEIDENTIFIER,
    @UserId UNIQUEIDENTIFIER
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT CAST (CASE WHEN EXISTS (SELECT 1
                                   FROM   dbo.Shops AS shop
                                   WHERE  shop.Id = @ShopId
                                          AND shop.IsDeleted = @IsDeleted
                                          AND (shop.OwnerUserId = @UserId
                                               OR EXISTS (SELECT 1
                                                          FROM   dbo.ShopMemberships AS membership
                                                          WHERE  membership.ShopId = shop.Id
                                                                 AND membership.UserId = @UserId
                                                                 AND membership.RoleName = N'Manager'
                                                                 AND membership.IsActive = 1
                                                                 AND membership.IsDeleted = @IsDeleted)
                                               OR EXISTS (SELECT 1
                                                          FROM   dbo.UserRoles AS userRole
                                                                 INNER JOIN
                                                                 dbo.Roles AS role
                                                                 ON role.Id = userRole.RoleId
                                                          WHERE  userRole.UserId = @UserId
                                                                 AND userRole.IsDeleted = @IsDeleted
                                                                 AND role.NormalizedName = N'PLATFORMADMIN'
                                                                 AND role.IsDeleted = @IsDeleted))) THEN 1 ELSE 0 END AS BIT);
END
