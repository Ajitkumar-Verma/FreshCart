using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;

namespace FreshCart.IService.Orders;
public interface IDirectPurchaseService
{
    /// <summary>Resolves a publicly sellable variant and quantity using server prices without reading or writing a cart; checkout verifies branch stock.</summary>
    /// <param name="request">Request.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Shopping.CartItem> GetItemAsync(DTOs.Orders.DirectPurchaseInput request, CancellationToken cancellationToken = default);
}
