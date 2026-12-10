namespace FreshCart.Common.Dto.Auditing;

/// <summary>Dedicated dto contract for AuditLogEntry.</summary>
public sealed class AuditLogEntry
{
    public Guid Id { get; set; }

    public Guid ActorUserId { get; set; }

    public string? ActorName { get; set; }

    public string? EntityDisplayName { get; set; }

    public string Action { get; set; } = string.Empty;

    public string EntityName { get; set; } = string.Empty;

    public string EntityId { get; set; } = string.Empty;

    public string? Details { get; set; }

    public DateTime CreatedOn { get; set; }
}
