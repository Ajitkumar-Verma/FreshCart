using FreshCart.Common.Catalog;
using FreshCart.Common.Contracts;
using FreshCart.Common.Orders;
using FreshCart.Common.Marketplace;
using Dapper;
using System.Data;
using FreshCart.Common.Constants;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Operations;
namespace FreshCart.Repository.Operations;
public sealed class ListQueryRepository(IUnitOfWork unitOfWork) : IListQueryRepository
{
    public Task<PageResult<OrderLookupResult>> OrdersAsync(OrderPageRequest request, bool isPlatformAdmin, CancellationToken cancellationToken = default)
    {
        return ReadAsync<OrderLookupResult>(StoredProcedure.Listing.Orders, new
        {
            Status = request.Status,
            Query = request.Query ?? string.Empty,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request, cancellationToken);
    }

    public Task<PageResult<OrderSummary>> MineAsync(OrderPageRequest request, Guid userId, CancellationToken cancellationToken = default)
    {
        return ReadAsync<OrderSummary>(StoredProcedure.Listing.Mine, new
        {
            Status = request.Status,
            UserId = userId,
            Query = request.Query ?? string.Empty,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request, cancellationToken);
    }

    public Task<PageResult<Product>> ProductsAsync(ProductPageRequest request, CancellationToken cancellationToken = default)
    {
        return ReadAsync<Product>(StoredProcedure.Listing.Products, new
        {
            request.ShopId,
            request.CategoryId,
            Search = request.Query,
            request.MinimumPrice,
            request.MaximumPrice,
            request.AvailableOnly,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request, cancellationToken);
    }

    public Task<PageResult<ShopMemberCandidate>> CandidatesAsync(Guid shopId, PageRequest request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        return ReadAsync<ShopMemberCandidate>(StoredProcedure.Listing.Candidates, new
        {
            ShopId = shopId,
            Query = request.Query ?? string.Empty,
            Skip = (request.Page - 1) * request.PageSize,
            Take = request.PageSize + 1
        }, request, cancellationToken);
    }

    private async Task<PageResult<T>> ReadAsync<T>(string procedure, object parameters, PageRequest request, CancellationToken cancellationToken)
    {
        return await unitOfWork.WithConnectionAsync(
            async (connection, transaction) =>
            {
                var command = new CommandDefinition(
                    commandText: procedure,
                    parameters: parameters,
                    transaction: transaction,
                    commandType: CommandType.StoredProcedure,
                    cancellationToken: cancellationToken);
                var rows = (await connection.QueryAsync<T>(command)).AsList();
                return new PageResult<T> { Items = rows.Take(request.PageSize).ToArray(), Page = request.Page, PageSize = request.PageSize, HasMore = rows.Count > request.PageSize };
            }, cancellationToken);
    }
}
