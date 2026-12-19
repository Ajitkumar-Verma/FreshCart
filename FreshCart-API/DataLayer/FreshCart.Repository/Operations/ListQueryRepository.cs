using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Contracts;
using FreshCart.Common.Marketplace;
using Dapper;
using System.Data;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Operations;

namespace FreshCart.Repository.Operations;
public sealed class ListQueryRepository : IListQueryRepository
{
    public Task<PageResult<Entities.Orders.OrderLookupPageRecord>> OrdersAsync(IUnitOfWork unitOfWork, PageArguments page, byte? status)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Orders.OrderLookupPageRecord>(unitOfWork, StoredProcedures.ListingOrders, page, new { Status = status });
    }

    public Task<PageResult<Entities.Orders.OrderSummaryPageRecord>> MineAsync(IUnitOfWork unitOfWork, PageArguments page, Guid userId, byte? status, DateOnly? from, DateOnly? to)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Orders.OrderSummaryPageRecord>(unitOfWork, StoredProcedures.ListingMine, page, new { UserId = userId, Status = status, From = from, To = to });
    }

    public Task<PageResult<Entities.Catalog.Product>> ProductsAsync(IUnitOfWork unitOfWork, PageArguments page, DTOs.Catalog.ProductPageInput request)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Catalog.Product>(unitOfWork, StoredProcedures.ListingProducts, page, new { request.ShopId, request.CategoryId, request.MinimumPrice, request.MaximumPrice, request.AvailableOnly });
    }

    public Task<PageResult<Entities.Marketplace.ShopMemberCandidate>> CandidatesAsync(IUnitOfWork unitOfWork, PageArguments page, Guid shopId)
    {
        return PagedStoredProcedure.QueryAsync<Entities.Marketplace.ShopMemberCandidate>(unitOfWork, StoredProcedures.ListingCandidates, page, new { ShopId = shopId });
    }

    private static async Task<PageResult<T>> ReadAsync<T>(IUnitOfWork unitOfWork, string procedure, object parameters, PageRequest request)
    {
        var rows = (await unitOfWork.Connection.QueryAsync<T>(
            procedure,
            parameters,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();

        return new PageResult<T>
        {
            Items = rows.Take(request.PageSize).ToArray(),
            Page = request.Page,
            PageSize = request.PageSize,
            HasMore = rows.Count > request.PageSize
        };
    }
}
