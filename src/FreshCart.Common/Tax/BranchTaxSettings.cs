
namespace FreshCart.Common.Tax;

public sealed class BranchTaxSettings : BranchTaxRequest
{
    public Guid BranchId { get; set; }

    public bool IsConfigured { get; set; }
}
