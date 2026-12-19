using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Marketplace;

/// <summary>Query string of the managed shop page: page, pageSize, query (name or slug), sort (name, slug, status), direction (asc, desc) and the optional status filter (0 pending, 1 approved, 2 suspended).</summary>
public sealed class SearchManagedShopsRequest : SortablePageRequest
{
    [Range(0, 2, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.Range)]
    public byte? Status { get; set; }
}
