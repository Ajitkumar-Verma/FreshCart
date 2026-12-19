using DTOs = FreshCart.Common.Dto;
namespace FreshCart.IService.Operations;
/// <summary>Reports the readiness of the application and of a shop.</summary>
public interface IReadinessService
{
    /// <summary>Returns restricted setup checks for an administrator or authorized shop manager without disclosing secrets.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="isPlatformAdmin">Is Platform Admin.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Operations.ReadinessReport> GetAsync(Guid? shopId, Guid actorUserId, bool isPlatformAdmin);

    /// <summary>Reports coarse database/schema readiness for health probes without configuration details.</summary>
    /// <returns>The operation result.</returns>
    Task<bool> IsReadyAsync();
}
