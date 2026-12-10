using FreshCart.Common.Orders;

namespace FreshCart.IService.Orders;

public interface IOrderDocumentService
{
    /// <summary>Renders an archived invoice version after checking owner or administrator access.</summary>
    Task<OrderPdf> GetVersionPdfAsync(Guid orderId, int revisionNumber, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);
    /// <summary>Saves immutable checkout details inside the caller's transaction.</summary>
    Task CaptureAsync(Guid orderId, CheckoutRequest request, Guid? couponShopId, Guid actorUserId, FreshCart.Common.Tax.CheckoutTaxSummary tax, CancellationToken cancellationToken = default);

    /// <summary>Returns saved purchase details and current payment and fulfillment states to the owner or an administrator.</summary>
    Task<OrderDocument> GetAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);

    /// <summary>Builds a printable PDF after verifying owner or administrator access.</summary>
    Task<OrderPdf> GetPdfAsync(Guid orderId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);
}

