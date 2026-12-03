using FreshCart.Common.Tax;
using FreshCart.Common.Shopping;

namespace FreshCart.IService.Tax;

public interface ITaxService
{
    /// <summary>Reads product tax settings after checking shop management access.</summary>
    Task<ProductTaxSettings> GetProductAsync(Guid productId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Saves a product's verified HSN and GST percentage under shop management authorization.</summary>
    Task<ProductTaxSettings> SetProductAsync(Guid productId, ProductTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Reads branch seller and delivery-tax settings after checking management access.</summary>
    Task<BranchTaxSettings> GetBranchAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Saves the seller GST registration and delivery-tax settings for an authorized branch.</summary>
    Task<BranchTaxSettings> SetBranchAsync(Guid shopId, Guid branchId, BranchTaxRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Extracts included GST after eligible discounts, chooses CGST/SGST or UTGST versus IGST from the delivery state, and preserves the amount charged.</summary>
    Task<CheckoutTaxSummary> CalculateAsync(IReadOnlyList<TaxShipmentInput> shipments, Address address, decimal discount, Guid? couponShopId, CancellationToken cancellationToken = default);
}
