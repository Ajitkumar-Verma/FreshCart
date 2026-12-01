IF OBJECT_ID(N'dbo.Tenant_GetByHostName', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Tenant_GetByHostName;
GO

IF OBJECT_ID(N'dbo.Tenant_GetBySlug', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Tenant_GetBySlug;
GO

IF OBJECT_ID(N'dbo.Tenant_GetById', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Tenant_GetById;
GO

IF OBJECT_ID(N'dbo.TenantAccessPredicate', N'IF') IS NOT NULL
    DROP FUNCTION dbo.TenantAccessPredicate;
GO

IF OBJECT_ID(N'dbo.TenantDomains', N'U') IS NOT NULL
    DROP TABLE dbo.TenantDomains;
GO

IF OBJECT_ID(N'dbo.Tenants', N'U') IS NOT NULL
    DROP TABLE dbo.Tenants;
GO
