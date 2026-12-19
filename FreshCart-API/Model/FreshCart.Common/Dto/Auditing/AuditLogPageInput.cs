using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Auditing;
public sealed class AuditLogPageInput : SortablePageRequest
{
    public Guid? ActorUserId { get; set; }

    public string? EntityName { get; set; }

    public string? Action { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }
}
