namespace FreshCart.Common.Persistence;

public sealed class TenantDescriptor
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string HostName { get; set; } = string.Empty;
}

public interface ITenantContext
{
    Guid? TenantId { get; }

    string? HostName { get; }

    string? Slug { get; }

    bool IsResolved { get; }

    void Set(Guid tenantId, string hostName, string slug);
}
