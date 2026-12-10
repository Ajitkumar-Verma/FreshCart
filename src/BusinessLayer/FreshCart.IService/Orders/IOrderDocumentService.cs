using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Orders;
public interface IOrderDocumentService
{
    /// <summary>Renders an archived invoice version after checking owner or administrator access.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="revisionNumber">Revision Number.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderPdf> GetVersionPdfAsync(Guid orderId, int revisionNumber, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);

    /// <summary>Saves immutable checkout details inside the caller's transaction.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="couponShopId">Coupon Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="tax">Tax.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task CaptureAsync(Guid orderId, DTOs.Orders.CheckoutInput request, Guid? couponShopId, Guid actorUserId, Entities.Tax.CheckoutTaxSummary tax, CancellationToken cancellationToken = default);

    /// <summary>Returns saved purchase details and current payment and fulfillment states to the owner or an administrator.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Orders.OrderDocument> GetAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);

    /// <summary>Builds a printable PDF after verifying owner or administrator access.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderPdf> GetPdfAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);
}
