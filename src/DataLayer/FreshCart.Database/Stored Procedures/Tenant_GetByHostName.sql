CREATE PROCEDURE dbo.Tenant_GetByHostName
    @HostName NVARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (1)
        tenant.Id,
        tenant.Name,
        tenant.Slug,
        domain.HostName
    FROM dbo.TenantDomains AS domain
    INNER JOIN dbo.Tenants AS tenant ON tenant.Id = domain.TenantId
    WHERE domain.HostName = LOWER(LTRIM(RTRIM(@HostName)))
      AND domain.IsDeleted = 0
      AND tenant.IsDeleted = 0
      AND tenant.IsActive = 1;
END;
