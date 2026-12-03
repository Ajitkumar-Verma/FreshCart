CREATE PROCEDURE dbo.ShopMembership_SearchCandidates
    @ShopId UNIQUEIDENTIFIER,
    @Query NVARCHAR(160),
    @Take INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@Take) account.Id AS UserId,
           COALESCE(NULLIF(account.DisplayName, N''), account.Email, N'') AS DisplayName,
           COALESCE(account.Email, N'') AS Email
    FROM dbo.AspNetUsers AS account
    INNER JOIN dbo.Shops AS shop ON shop.Id = @ShopId AND shop.IsDeleted = 0
    WHERE account.IsDeleted = 0
      AND account.Id <> shop.OwnerUserId
      AND LEN(@Query) >= 2
      AND (CHARINDEX(@Query, account.DisplayName) > 0
           OR CHARINDEX(@Query, account.Email) > 0
           OR account.Id = TRY_CONVERT(UNIQUEIDENTIFIER, @Query))
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.ShopMemberships AS membership
          WHERE membership.ShopId = @ShopId
            AND membership.UserId = account.Id
            AND membership.IsDeleted = 0
      )
    ORDER BY DisplayName, Email, account.Id;
END;
