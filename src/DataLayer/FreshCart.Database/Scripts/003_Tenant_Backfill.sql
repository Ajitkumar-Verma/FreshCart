DECLARE @DefaultTenantId UNIQUEIDENTIFIER;

IF NOT EXISTS (SELECT 1 FROM dbo.Tenants WHERE Slug = N'default')
BEGIN
    INSERT dbo.Tenants (Id, Name, Slug, IsActive)
    VALUES ('aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa', N'FreshCart Default', N'default', 1);
END;

SELECT @DefaultTenantId = Id
FROM dbo.Tenants
WHERE Slug = N'default'
  AND IsDeleted = 0;

UPDATE dbo.AspNetUsers
SET TenantId = @DefaultTenantId
WHERE TenantId IS NULL;

UPDATE dbo.Shops
SET TenantId = @DefaultTenantId
WHERE TenantId IS NULL;

IF EXISTS (SELECT 1 FROM dbo.Shops WHERE TenantId IS NULL)
    THROW 51001, 'Tenant backfill failed for dbo.Shops.', 1;

IF EXISTS (SELECT 1 FROM dbo.Shops AS shops LEFT JOIN dbo.Tenants AS tenants ON tenants.Id = shops.TenantId WHERE tenants.Id IS NULL)
    THROW 51002, 'One or more dbo.Shops rows reference a missing tenant.', 1;


IF NOT EXISTS (SELECT 1 FROM dbo.TenantDomains WHERE HostName = N'localhost')
BEGIN
    INSERT dbo.TenantDomains (Id, TenantId, HostName, IsPrimary)
    VALUES ('bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb', @DefaultTenantId, N'localhost', 1);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.TenantDomains WHERE HostName = N'127.0.0.1')
BEGIN
    INSERT dbo.TenantDomains (Id, TenantId, HostName, IsPrimary)
    VALUES ('cccccccc-cccc-4ccc-8ccc-cccccccccccc', @DefaultTenantId, N'127.0.0.1', 0);
END;
