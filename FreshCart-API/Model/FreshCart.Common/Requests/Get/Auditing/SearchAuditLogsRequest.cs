using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Auditing;

/// <summary>Query string of the audit log page: page, pageSize, query (record, account, entity or action), sort (record, actor, action, date), direction (asc, desc) and the optional actorUserId, entityName, action, fromDate and toDate filters.</summary>
public sealed class SearchAuditLogsRequest : SortablePageRequest
{
    public Guid? ActorUserId { get; set; }

    [MaxLength(ValidationLimits.AuditLogFilterMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? EntityName { get; set; }

    [MaxLength(ValidationLimits.AuditLogFilterMaximumLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Action { get; set; }

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }
}
