using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Persistence;

namespace FreshCart.IService.Orders;
/// <summary>Saves, reads and renders the immutable purchase documents and invoice versions of an order.</summary>
public interface IOrderDocumentService
{
    /// <summary>Renders an archived invoice version after checking owner or administrator access.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="revisionNumber">Revision Number.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Files.FileContent> GetVersionPdfAsync(Guid orderId, int revisionNumber, Guid actorUserId, bool isPlatformAdmin);

    /// <summary>Saves immutable checkout details inside the caller's transaction.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="couponShopId">Coupon Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="tax">Tax.</param>
    /// <returns>The operation result.</returns>
    Task CaptureAsync(IUnitOfWork unitOfWork, Guid orderId, DTOs.Orders.CheckoutInput request, Guid? couponShopId, Guid actorUserId, DTOs.Tax.CheckoutTaxSummary tax);

    /// <summary>Returns saved purchase details and current payment and fulfillment states to the owner or an administrator.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderDocument> GetAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin);

    /// <summary>Returns the saved purchase details like <see cref="GetAsync(Guid, Guid, bool)"/>, reading through the caller's open unit of work so the caller's uncommitted changes are included.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Orders.OrderDocument> GetAsync(IUnitOfWork unitOfWork, Guid orderId, Guid actorUserId, bool isPlatformAdmin);

    /// <summary>Builds a printable PDF after verifying owner or administrator access.</summary>
    /// <param name="orderId">Order Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Files.FileContent> GetPdfAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin);
}
