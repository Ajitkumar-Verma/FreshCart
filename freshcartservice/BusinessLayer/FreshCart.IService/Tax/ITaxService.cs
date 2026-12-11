using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Tax;
public interface ITaxService
{
    /// <summary>Reads product tax settings after checking shop management access.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Tax.ProductTaxSettings> GetProductAsync(Guid productId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Saves a product's verified HSN and GST percentage under shop management authorization.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Tax.ProductTaxSettings> SetProductAsync(Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Reads branch seller and delivery-tax settings after checking management access.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Tax.BranchTaxSettings> GetBranchAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Saves the seller GST registration and delivery-tax settings for an authorized branch.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Tax.BranchTaxSettings> SetBranchAsync(Guid shopId, Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Extracts included GST after eligible discounts, chooses CGST/SGST or UTGST versus IGST from the delivery state, and preserves the amount charged.</summary>
    /// <param name="shipments">Shipments.</param>
    /// <param name="address">Address.</param>
    /// <param name="discount">Discount.</param>
    /// <param name="couponShopId">Coupon Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Tax.CheckoutTaxSummary> CalculateAsync(IReadOnlyList<DTOs.Tax.TaxShipmentInput> shipments, Entities.Shopping.Address address, decimal discount, Guid? couponShopId, CancellationToken cancellationToken = default);
}
