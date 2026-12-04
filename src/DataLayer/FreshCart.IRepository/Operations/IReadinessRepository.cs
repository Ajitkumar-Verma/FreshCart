using FreshCart.Common.Operations;

namespace FreshCart.IRepository.Operations;

public interface IReadinessRepository
{
    /// <summary>Checks declared Identity natural-key widths without reading user credential values or modifying data.</summary>
    Task<bool> AreIdentityIndexesReadyAsync(CancellationToken cancellationToken = default);

    /// <summary>Opens the configured database connection without exposing its connection string.</summary>
    Task<bool> CanConnectAsync(CancellationToken cancellationToken = default);

    /// <summary>Checks presence of the current checkout, tax and payment schema objects.</summary>
    Task<bool> IsSchemaReadyAsync(CancellationToken cancellationToken = default);

    /// <summary>Reads coarse setup checks for an already authorized shop.</summary>
    Task<ShopReadiness> GetShopAsync(Guid shopId, CancellationToken cancellationToken = default);
}
