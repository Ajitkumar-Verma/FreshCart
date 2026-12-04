using FreshCart.Common.Operations;

namespace FreshCart.IService.Operations;

public interface IReadinessService
{
    /// <summary>Returns restricted setup checks for an administrator or authorized shop manager without disclosing secrets.</summary>
    Task<ReadinessReport> GetAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin, CancellationToken cancellationToken = default);

    /// <summary>Reports coarse database/schema readiness for health probes without configuration details.</summary>
    Task<bool> IsReadyAsync(CancellationToken cancellationToken = default);
}
