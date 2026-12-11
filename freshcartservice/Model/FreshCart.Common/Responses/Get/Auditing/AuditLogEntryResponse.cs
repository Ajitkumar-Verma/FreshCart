namespace FreshCart.Common.Responses.Get.Auditing;

/// <summary>Dedicated response contract for AuditLogEntry.</summary>
public sealed class AuditLogEntryResponse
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
