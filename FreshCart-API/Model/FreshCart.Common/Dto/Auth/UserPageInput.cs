using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Auth;
public sealed class UserPageInput : SortablePageRequest
{
    public string? Role { get; set; }
}
