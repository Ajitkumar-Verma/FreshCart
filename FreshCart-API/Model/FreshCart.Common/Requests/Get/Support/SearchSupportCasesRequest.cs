using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Support;

/// <summary>Query string of the shop support case page: page, pageSize, query (subject, order number or product), sort (subject, order, status, createdOn), direction (asc, desc) and the optional status filter (0 open, 1 closed).</summary>
public sealed class SearchSupportCasesRequest : SortablePageRequest
{
    [Range(ValidationLimits.SupportSupportStatusStatusMinimum, ValidationLimits.SupportSupportStatusStatusMaximum, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte? Status { get; set; }
}
