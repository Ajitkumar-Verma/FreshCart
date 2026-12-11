using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using Entities = FreshCart.Common.Entities;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Shopping;

namespace FreshCart.Service.Shopping;
public sealed class ShoppingSuggestionService(
    IShoppingSuggestionRepository suggestions,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IShoppingSuggestionService
{
    public async Task<Entities.Shopping.ShoppingPreference> GetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return await suggestions.GetAsync(userId, cancellationToken) ?? new Entities.Shopping.ShoppingPreference();
    }

    public async Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await suggestions.DeleteAsync(userId, cancellationToken);
        return;
    }

    public async Task<IReadOnlyList<Entities.Catalog.Product>> SuggestAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        return (await GetAsync(userId, cancellationToken)).RecommendationsEnabled ? await suggestions.SuggestAsync(userId, cancellationToken) : Array.Empty<Entities.Catalog.Product>();
    }

    public async Task SetAsync(Guid userId, Entities.Shopping.ShoppingPreference request, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (await suggestions.GetAsync(userId, cancellationToken)is null)
                await suggestions.CreateAsync(userId, request.RecommendationsEnabled, cancellationToken);
            else
                await suggestions.UpdateAsync(userId, request.RecommendationsEnabled, cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }
}
