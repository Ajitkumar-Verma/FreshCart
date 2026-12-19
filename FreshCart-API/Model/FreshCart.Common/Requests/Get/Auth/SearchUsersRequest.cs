using System.ComponentModel.DataAnnotations;
using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;

namespace FreshCart.Common.Requests.Get.Auth;

/// <summary>Query string of the administrator user page: page, pageSize, query, sort (name, email, phone, roles, createdOn), direction (asc, desc) and the optional role filter.</summary>
public sealed class SearchUsersRequest : SortablePageRequest
{
    [MaxLength(PagingPolicy.MaximumSortLength, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = ValidationKeys.MaxLength)]
    public string? Role { get; set; }
}
