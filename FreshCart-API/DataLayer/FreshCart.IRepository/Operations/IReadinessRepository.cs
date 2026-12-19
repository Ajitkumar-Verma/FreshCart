using FreshCart.Common.Persistence;
using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Operations;
public interface IReadinessRepository
{
    /// <summary>Checks declared Identity natural-key widths without reading user credential values or modifying data.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <returns>The operation result.</returns>
    Task<bool> AreIdentityIndexesReadyAsync(IUnitOfWork unitOfWork);

    /// <summary>Opens the configured database connection without exposing its connection string.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <returns>The operation result.</returns>
    Task<bool> CanConnectAsync(IUnitOfWork unitOfWork);

    /// <summary>Checks presence of the current checkout, tax and payment schema objects.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsSchemaReadyAsync(IUnitOfWork unitOfWork);

    /// <summary>Reads coarse setup checks for an already authorized shop.</summary>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="shopId">Shop Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Operations.ShopReadiness> GetShopAsync(IUnitOfWork unitOfWork, Guid shopId);
}
