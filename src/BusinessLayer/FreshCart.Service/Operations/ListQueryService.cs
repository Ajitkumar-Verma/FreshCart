using FreshCart.Common.Catalog;
using FreshCart.Common.Contracts;
using FreshCart.Common.Orders;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Operations;
using FreshCart.IService.Operations;

namespace FreshCart.Service.Operations;
public sealed class ListQueryService(IListQueryRepository lists, IShopRepository shops) : IListQueryService
{
    public Task<PageResult<OrderLookupResult>> OrdersAsync(OrderPageRequest request, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        if (!isPlatformAdmin)
            throw new ForbiddenAppException();
        Validate(request);

        return lists.OrdersAsync(request, isPlatformAdmin, cancellationToken);
    }

    public Task<PageResult<OrderSummary>> MineAsync(OrderPageRequest request, Guid userId, CancellationToken cancellationToken = default)
    {
        Validate(request);

        return lists.MineAsync(request, userId, cancellationToken);
    }

    public Task<PageResult<Product>> ProductsAsync(ProductPageRequest request, CancellationToken cancellationToken = default)
    {
        Validate(request);
        if (request.MinimumPrice > request.MaximumPrice)
            throw new ValidationAppException();

        return lists.ProductsAsync(request, cancellationToken);
    }

    public async Task<PageResult<ShopMemberCandidate>> CandidatesAsync(Guid shopId, PageRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        if (!await shops.CanManageMembershipsAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
        Validate(request);

        return await lists.CandidatesAsync(shopId, request, actorUserId, cancellationToken);
    }

    private static void Validate(PageRequest request)
    {
        if (request.Page is < 1 or > PagingPolicy.MaximumPage || request.PageSize is < 1 or > PagingPolicy.MaximumSize || request.Query?.Length > PagingPolicy.MaximumQueryLength)
            throw new ValidationAppException();
        request.Query = request.Query?.Trim();
    }
}
