using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Support;
public sealed class SupportCasePageInput : SortablePageRequest
{
    public byte? Status { get; set; }
}
