namespace FreshCart.Common.Entities.Operations;
public sealed class ShopReadiness
{
    public bool Approved { get; set; }

    public bool HasBranch { get; set; }

    public bool HasCatalog { get; set; }

    public bool HasStock { get; set; }

    public bool HasDelivery { get; set; }

    public bool HasTaxSettings { get; set; }
}
