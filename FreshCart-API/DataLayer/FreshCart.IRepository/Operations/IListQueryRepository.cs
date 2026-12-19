using FreshCart.Common.Persistence;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Contracts;
using FreshCart.Common.Marketplace;

namespace FreshCart.IRepository.Operations;
public interface IListQueryRepository
{
    /// <summary>Searches all orders for an administrator with stable ordering and bounded pages.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="request">Request.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task<PageResult<Entities.Orders.OrderLookupResult>> OrdersAsync(IUnitOfWork unitOfWork, DTOs.Orders.OrderPageInput request, bool isPlatformAdmin);

    /// <summary>Pages only the signed-in account orders with number and purchased-product filters.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="request">Request.</param>
    /// <param name="userId">User Id.</param>
    /// <returns>The operation result.</returns>
    Task<PageResult<Entities.Orders.OrderSummary>> MineAsync(IUnitOfWork unitOfWork, DTOs.Orders.OrderPageInput request, Guid userId);

    /// <summary>Pages the sellable catalog using the existing price, availability, shop and category filters.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="request">Request.</param>
    /// <returns>The operation result.</returns>
    Task<PageResult<Entities.Catalog.Product>> ProductsAsync(IUnitOfWork unitOfWork, DTOs.Catalog.ProductPageInput request);

    /// <summary>Pages named accounts not already in the team under owner or Manager authorization.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<PageResult<Entities.Marketplace.ShopMemberCandidate>> CandidatesAsync(IUnitOfWork unitOfWork, Guid shopId, PageRequest request, Guid actorUserId);
}
