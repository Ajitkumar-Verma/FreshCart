using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Validation;
public sealed class ActivePageInput : SortablePageRequest
{
    public bool? IsActive { get; set; }
}
