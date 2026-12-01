IF NOT EXISTS (SELECT 1 FROM dbo.Tenants WHERE Slug = N'default')
BEGIN
    INSERT dbo.Tenants (Id, Name, Slug, IsActive)
    VALUES ('aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa', N'FreshCart Default', N'default', 1);
END;

UPDATE dbo.AspNetUsers
SET TenantId = 'aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa'
WHERE TenantId IS NULL;

UPDATE dbo.Shops
SET TenantId = 'aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa'
WHERE TenantId IS NULL;

IF NOT EXISTS (SELECT 1 FROM dbo.TenantDomains WHERE HostName = N'localhost')
BEGIN
    INSERT dbo.TenantDomains (Id, TenantId, HostName, IsPrimary)
    VALUES ('bbbbbbbb-bbbb-4bbb-8bbb-bbbbbbbbbbbb', 'aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa', N'localhost', 1);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.TenantDomains WHERE HostName = N'127.0.0.1')
BEGIN
    INSERT dbo.TenantDomains (Id, TenantId, HostName, IsPrimary)
    VALUES ('cccccccc-cccc-4ccc-8ccc-cccccccccccc', 'aaaaaaaa-aaaa-4aaa-8aaa-aaaaaaaaaaaa', N'127.0.0.1', 0);
END;
