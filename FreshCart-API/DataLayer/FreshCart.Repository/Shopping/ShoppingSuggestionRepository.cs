using Entities = FreshCart.Common.Entities;
using System.Data;
using Dapper;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;

namespace FreshCart.Repository.Shopping;

public class ShoppingSuggestionRepository : IShoppingSuggestionRepository
{
    public async Task<Entities.Shopping.ShoppingPreference?> GetAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return await unitOfWork.Connection.QuerySingleOrDefaultAsync<Entities.Shopping.ShoppingPreference>(
            StoredProcedures.ShoppingSuggestionsGet,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IReadOnlyList<Entities.Catalog.Product>> SuggestAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return (await unitOfWork.Connection.QueryAsync<Entities.Catalog.Product>(
            StoredProcedures.ShoppingSuggestionsSuggest,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
    }

    public async Task CreateAsync(IUnitOfWork unitOfWork, Guid userId, bool enabled)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingSuggestionsCreate,
            new
            {
                UserId = userId,
                RecommendationsEnabled = enabled
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task UpdateAsync(IUnitOfWork unitOfWork, Guid userId, bool enabled)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingSuggestionsUpdate,
            new
            {
                UserId = userId,
                RecommendationsEnabled = enabled
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }

    public async Task DeleteAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        await unitOfWork.Connection.ExecuteAsync(
            StoredProcedures.ShoppingSuggestionsDelete,
            new
            {
                UserId = userId
            },
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure);
    }
}
