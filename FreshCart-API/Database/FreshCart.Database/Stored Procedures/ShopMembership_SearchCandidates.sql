CREATE PROCEDURE dbo.ShopMembership_SearchCandidates
(
    @ShopId UNIQUEIDENTIFIER,
    @Query NVARCHAR (160),
    @Take INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IsDeleted BIT = 0;

    SELECT   TOP (@Take) account.Id AS UserId,
                         COALESCE (NULLIF (account.DisplayName, N''), account.Email, N'') AS DisplayName,
                         COALESCE ((SELECT STRING_AGG(role.Name, N', ')
                                    FROM   dbo.UserRoles AS assignment
                                           INNER JOIN
                                           dbo.Roles AS role
                                           ON role.Id = assignment.RoleId
                                              AND role.IsDeleted = @IsDeleted
                                    WHERE  assignment.UserId = account.Id
                                           AND assignment.IsDeleted = @IsDeleted), N'') AS ApplicationRoles,
                         CAST (CASE WHEN EXISTS (SELECT 1
                                                 FROM   dbo.UserRoles AS assignment
                                                        INNER JOIN
                                                        dbo.Roles AS role
                                                        ON role.Id = assignment.RoleId
                                                           AND role.IsDeleted = @IsDeleted
                                                 WHERE  assignment.UserId = account.Id
                                                        AND assignment.IsDeleted = @IsDeleted
                                                        AND role.NormalizedName IN (N'SHOPOWNER', N'SHOPSTAFF', N'PLATFORMADMIN')) THEN 1 ELSE 0 END AS BIT) AS CanUseShopDesk,
                         COALESCE (account.Email, N'') AS Email
    FROM     dbo.Users AS account
             INNER JOIN
             dbo.Shops AS shop
             ON shop.Id = @ShopId
                AND shop.IsDeleted = @IsDeleted
    WHERE    account.IsDeleted = @IsDeleted
             AND account.Id <> shop.OwnerUserId
             AND LEN(@Query) >= 2
             AND (CHARINDEX(@Query, account.DisplayName) > 0
                  OR CHARINDEX(@Query, account.Email) > 0
                  OR account.Id = TRY_CONVERT (UNIQUEIDENTIFIER, @Query))
             AND NOT EXISTS (SELECT 1
                             FROM   dbo.ShopMemberships AS membership
                             WHERE  membership.ShopId = @ShopId
                                    AND membership.UserId = account.Id
                                    AND membership.IsDeleted = @IsDeleted)
    ORDER BY DisplayName, Email, account.Id;
END
