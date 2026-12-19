using FreshCart.Common.Contracts;

namespace FreshCart.Common.Dto.Shopping;
public sealed class LoyaltyLedgerPageInput : SortablePageRequest
{
    public string? Type { get; set; }
}
