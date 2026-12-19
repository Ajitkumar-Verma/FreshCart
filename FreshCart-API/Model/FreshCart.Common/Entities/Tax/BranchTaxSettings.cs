using Entities = FreshCart.Common.Entities;
namespace FreshCart.Common.Entities.Tax;
public sealed class BranchTaxSettings : Entities.Tax.BranchTaxConfiguration
{
    public Guid BranchId { get; set; }

    public bool IsConfigured { get; set; }
}
