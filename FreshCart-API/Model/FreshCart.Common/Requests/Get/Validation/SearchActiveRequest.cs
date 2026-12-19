using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Validation;

/// <summary>Query string of the paged lists that filter on the active flag (branches, delivery zones, delivery slots, coupons): page, pageSize, query, sort, direction and the optional isActive.</summary>
public sealed class SearchActiveRequest : SortablePageRequest
{
    public bool? IsActive { get; set; }
}
