using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Persistence;

namespace FreshCart.IService.Orders;
/// <summary>Resolves a single variant as a purchasable line without using the saved cart.</summary>
public interface IDirectPurchaseService
{
    /// <summary>Resolves a publicly sellable variant and quantity using server prices without reading or writing a cart; checkout verifies branch stock.</summary>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.CartItem> GetItemAsync(DTOs.Orders.DirectPurchaseInput request);

    /// <summary>Resolves a publicly sellable variant and quantity like <see cref="GetItemAsync(DTOs.Orders.DirectPurchaseInput)"/>, reading through the caller's open unit of work.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Shopping.CartItem> GetItemAsync(IUnitOfWork unitOfWork, DTOs.Orders.DirectPurchaseInput request);
}
