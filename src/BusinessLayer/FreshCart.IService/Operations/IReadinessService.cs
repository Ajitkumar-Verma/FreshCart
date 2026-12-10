using Entities = FreshCart.Common.Entities;
namespace FreshCart.IService.Operations;
public interface IReadinessService
{
    /// <summary>Returns restricted setup checks for an administrator or authorized shop manager without disclosing secrets.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Operations.ReadinessReport> GetAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);

    /// <summary>Reports coarse database/schema readiness for health probes without configuration details.</summary>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> IsReadyAsync(CancellationToken cancellationToken = default);
}
