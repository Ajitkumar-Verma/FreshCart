using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Contracts;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Operations;
using FreshCart.IService.Operations;

namespace FreshCart.Service.Operations;
public sealed class ListQueryService(
    ICoreServices coreServices,
    IListQueryRepository lists,
    IShopRepository shops
)
    : ServiceBase(coreServices), IListQueryService
{
    public async Task<PageResult<DTOs.Orders.OrderLookupResult>> OrdersAsync(DTOs.Orders.OrderPageInput request, bool isPlatformAdmin)
    {
        Guard.ThrowIfNot<ForbiddenAppException>(isPlatformAdmin, AppErrorCodes.Forbidden);

        var page = PageArguments.From(request, ListSortKeys.OrderSearch);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await lists.OrdersAsync(unitOfWork, page, request.Status);

        return rows.Map(row => Mapper.Map<Entities.Orders.OrderLookupPageRecord, DTOs.Orders.OrderLookupResult>(row));
    }

    public async Task<PageResult<DTOs.Orders.OrderSummary>> MineAsync(DTOs.Orders.OrderPageInput request, Guid userId)
    {
        Guard.ThrowIf<ValidationAppException>(request.From > request.To, AppErrorCodes.Validation);

        var page = PageArguments.From(request, ListSortKeys.MyOrders);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await lists.MineAsync(unitOfWork, page, userId, request.Status, request.From, request.To);

        return rows.Map(row => Mapper.Map<Entities.Orders.OrderSummaryPageRecord, DTOs.Orders.OrderSummary>(row));
    }

    public async Task<PageResult<DTOs.Catalog.Product>> ProductsAsync(DTOs.Catalog.ProductPageInput request)
    {
        var page = PageArguments.From(request, ListSortKeys.Products);
        Guard.ThrowIf<ValidationAppException>(request.MinimumPrice > request.MaximumPrice, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork();

        return (await lists.ProductsAsync(unitOfWork, page, request)).Map(Mapper.Map<DTOs.Catalog.Product>);
    }

    public async Task<PageResult<DTOs.Marketplace.ShopMemberCandidate>> CandidatesAsync(Guid shopId, SortablePageRequest request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageMembershipsAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);

        var page = PageArguments.From(request, ListSortKeys.Candidates);

        return (await lists.CandidatesAsync(unitOfWork, page, shopId)).Map(Mapper.Map<DTOs.Marketplace.ShopMemberCandidate>);
    }

    /// <summary>Checks the paging rules and trims the search query.</summary>
    /// <param name="request">The page request; its query is trimmed in place.</param>
    private static void Validate(PageRequest request)
    {
        Guard.ThrowIf<ValidationAppException>(request.Page is < 1 or > PagingPolicy.MaximumPage || request.PageSize is < 1 or > PagingPolicy.MaximumSize || request.Query?.Length > PagingPolicy.MaximumQueryLength, AppErrorCodes.Validation);

        request.Query = request.Query?.Trim();
    }
}
