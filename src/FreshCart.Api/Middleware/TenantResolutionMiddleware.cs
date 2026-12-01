using FreshCart.Common.Persistence;
using FreshCart.Common.Exceptions;
using FreshCart.IRepository.Marketplace;
using System.Security.Claims;

namespace FreshCart.Api.Middleware;

public sealed class TenantResolutionMiddleware(
    RequestDelegate next,
    IWebHostEnvironment environment,
    ILogger<TenantResolutionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext, ITenantRepository tenants)
    {
        var hostName = context.Request.Host.Host.Trim().ToLowerInvariant();
        TenantDescriptor? tenant = null;

        if (!IsSharedHost(hostName, environment))
        {
            tenant = await tenants.GetByHostNameAsync(hostName, context.RequestAborted);
            if (tenant is null)
            {
                var slug = GetTenantSlug(hostName);
                if (!string.IsNullOrWhiteSpace(slug))
                {
                    tenant = await tenants.GetBySlugAsync(slug, context.RequestAborted);
                }
            }
        }

        if (tenant is null && environment.IsDevelopment())
        {
            var tenantValue = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
            if (Guid.TryParse(tenantValue, out var tenantId))
            {
                tenant = await tenants.GetByIdAsync(tenantId, context.RequestAborted);
            }
            else if (!string.IsNullOrWhiteSpace(tenantValue))
            {
                tenant = await tenants.GetBySlugAsync(tenantValue.Trim(), context.RequestAborted);
            }
        }

        if (tenant is null && environment.IsDevelopment() && IsSharedHost(hostName, environment))
            tenant = await tenants.GetBySlugAsync("default", context.RequestAborted);

        if (tenant is null)
            throw new NotFoundAppException();

        if (tenant is not null)
        {
            var claimTenant = context.User.FindFirstValue("tenant_id");
            if (context.User.Identity?.IsAuthenticated == true &&
                (!Guid.TryParse(claimTenant, out var claimTenantId) || claimTenantId != tenant.Id))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return;
            }

            tenantContext.Set(tenant.Id, hostName, tenant.Slug);
        }

        await next(context);
    }

    private static string? GetTenantSlug(string hostName)
    {
        var labels = hostName.Split('.', StringSplitOptions.RemoveEmptyEntries);
        return labels.Length > 2 ? labels[0] : null;
    }

    private static bool IsSharedHost(string hostName, IWebHostEnvironment environment)
    {
        return environment.IsDevelopment() && hostName is "localhost" or "127.0.0.1";
    }
}
