namespace FreshCart.Common.Persistence;

public sealed class TenantContext : ITenantContext
{
    public Guid? TenantId { get; private set; }

    public string? HostName { get; private set; }

    public string? Slug { get; private set; }

    public bool IsResolved => TenantId.HasValue;

    public void Set(Guid tenantId, string hostName, string slug)
    {
        TenantId = tenantId;
        HostName = hostName;
        Slug = slug;
    }
}
