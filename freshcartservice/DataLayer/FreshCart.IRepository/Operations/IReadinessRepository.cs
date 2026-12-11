using Entities = FreshCart.Common.Entities;
namespace FreshCart.IRepository.Operations;
public interface IReadinessRepository
{
    /// <summary>Checks declared Identity natural-key widths without reading user credential values or modifying data.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> AreIdentityIndexesReadyAsync(CancellationToken cancellationToken = default);

    /// <summary>Opens the configured database connection without exposing its connection string.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> CanConnectAsync(CancellationToken cancellationToken = default);

    /// <summary>Checks presence of the current checkout, tax and payment schema objects.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsSchemaReadyAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads coarse setup checks for an already authorized shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Operations.ShopReadiness> GetShopAsync(Guid shopId, CancellationToken cancellationToken = default);
}
