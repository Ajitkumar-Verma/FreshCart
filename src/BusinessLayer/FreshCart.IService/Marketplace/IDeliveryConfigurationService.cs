using FreshCart.Common.Marketplace;

namespace FreshCart.IService.Marketplace;
public interface IDeliveryConfigurationService
{
    /// <summary>Lists active delivery zones matching a postal code.</summary>
    /// <param name="postalCode">Postal Code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DeliveryZone>> GetZonesByPostalCodeAsync(string postalCode, CancellationToken cancellationToken = default);

    /// <summary>Lists zones configured for a shop branch after verifying shop management.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DeliveryZone>> GetZonesForManagementAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates one delivery zone for a managed branch.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DeliveryZone> CreateZoneAsync(Guid shopId, Guid branchId, DeliveryZoneRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one delivery zone after verifying its branch belongs to a managed shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="zoneId">Zone Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DeliveryZone> UpdateZoneAsync(Guid shopId, Guid branchId, Guid zoneId, DeliveryZoneRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one delivery zone.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="zoneId">Zone Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteZoneAsync(Guid shopId, Guid branchId, Guid zoneId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists active slot templates configured for a shop branch.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DeliverySlot>> GetSlotsAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists available delivery windows and remaining capacity for the requested branch and date.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="deliveryDate">Delivery Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DeliverySlotAvailability>> GetAvailableSlotsAsync(Guid branchId, DateOnly deliveryDate, CancellationToken cancellationToken = default);

    /// <summary>Creates one recurring delivery slot template.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DeliverySlot> CreateSlotAsync(Guid shopId, Guid branchId, DeliverySlotRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one recurring delivery slot template.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="slotId">Slot Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DeliverySlot> UpdateSlotAsync(Guid shopId, Guid branchId, Guid slotId, DeliverySlotRequest request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one delivery slot template.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="slotId">Slot Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteSlotAsync(Guid shopId, Guid branchId, Guid slotId, Guid actorUserId, CancellationToken cancellationToken = default);
}
