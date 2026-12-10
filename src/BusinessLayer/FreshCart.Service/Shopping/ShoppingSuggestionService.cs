using Entities = FreshCart.Common.Entities;
using System.Data;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Shopping;

namespace FreshCart.Service.Shopping;
public sealed class ShoppingSuggestionService(IShoppingSuggestionRepository suggestions, IUnitOfWork unitOfWork) : IShoppingSuggestionService
{
    public async Task<Entities.Shopping.ShoppingPreference> GetAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await suggestions.GetAsync(userId, cancellationToken) ?? new Entities.Shopping.ShoppingPreference();
    }

    public Task DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return suggestions.DeleteAsync(userId, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Catalog.Product>> SuggestAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return (await GetAsync(userId, cancellationToken)).RecommendationsEnabled ? await suggestions.SuggestAsync(userId, cancellationToken) : Array.Empty<Entities.Catalog.Product>();
    }

    public async Task SetAsync(Guid userId, Entities.Shopping.ShoppingPreference request, CancellationToken cancellationToken = default)
    {
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (await suggestions.GetAsync(userId, cancellationToken)is null)
                await suggestions.CreateAsync(userId, request.RecommendationsEnabled, cancellationToken);
            else
                await suggestions.UpdateAsync(userId, request.RecommendationsEnabled, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
