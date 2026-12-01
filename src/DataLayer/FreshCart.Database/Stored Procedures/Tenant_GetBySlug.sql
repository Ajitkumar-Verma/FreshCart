CREATE PROCEDURE dbo.Tenant_GetBySlug
    @Slug NVARCHAR(120)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1)
        tenant.Id,
        tenant.Name,
        tenant.Slug,
        domain.HostName
    FROM dbo.Tenants AS tenant
    LEFT JOIN dbo.TenantDomains AS domain
        ON domain.TenantId = tenant.Id
        AND domain.IsPrimary = 1
        AND domain.IsDeleted = 0
    WHERE tenant.Slug = LOWER(LTRIM(RTRIM(@Slug)))
      AND tenant.IsDeleted = 0
      AND tenant.IsActive = 1;
END;
