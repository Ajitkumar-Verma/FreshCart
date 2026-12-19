using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Persistence;

namespace FreshCart.IService.Tax;
/// <summary>GST settings and tax calculation.</summary>
public interface ITaxService
{
    /// <summary>Reads product tax settings after checking shop management access.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Tax.ProductTaxSettings> GetProductAsync(Guid productId, Guid actorUserId);

    /// <summary>Saves a product's verified HSN and GST percentage under shop management authorization.</summary>
    /// <param name="productId">Product Id.</param>
    /// <param name="input">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Tax.ProductTaxSettings> SetProductAsync(Guid productId, DTOs.Tax.ProductTaxInput input, Guid actorUserId);

    /// <summary>Reads branch seller and delivery-tax settings after checking management access.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Tax.BranchTaxSettings> GetBranchAsync(Guid shopId, Guid branchId, Guid actorUserId);

    /// <summary>Saves the seller GST registration and delivery-tax settings for an authorized branch.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="input">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Tax.BranchTaxSettings> SetBranchAsync(Guid shopId, Guid branchId, DTOs.Tax.BranchTaxInput input, Guid actorUserId);

    /// <summary>Extracts included GST after eligible discounts, chooses CGST/SGST or UTGST versus IGST from the delivery state, and preserves the amount charged.</summary>
    /// <param name="shipments">Shipments.</param>
    /// <param name="address">Address.</param>
    /// <param name="discount">Discount.</param>
    /// <param name="couponShopId">Coupon Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Tax.CheckoutTaxSummary> CalculateAsync(IReadOnlyList<DTOs.Tax.TaxShipmentInput> shipments, DTOs.Shopping.Address address, decimal discount, Guid? couponShopId);

    /// <summary>Extracts included GST like <see cref="CalculateAsync(IReadOnlyList{DTOs.Tax.TaxShipmentInput}, Entities.Shopping.Address, decimal, Guid?)"/> but reads tax settings through the caller's open unit of work, so the calculation joins the caller's transaction.</summary>
    /// <param name="unitOfWork">Connection and transaction owner of the caller.</param>
    /// <param name="shipments">Shipments.</param>
    /// <param name="address">Address.</param>
    /// <param name="discount">Discount.</param>
    /// <param name="couponShopId">Coupon Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Tax.CheckoutTaxSummary> CalculateAsync(IUnitOfWork unitOfWork, IReadOnlyList<DTOs.Tax.TaxShipmentInput> shipments, DTOs.Shopping.Address address, decimal discount, Guid? couponShopId);
}
