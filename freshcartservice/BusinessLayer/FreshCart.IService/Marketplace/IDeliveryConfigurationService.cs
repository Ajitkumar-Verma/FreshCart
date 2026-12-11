using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Marketplace;

namespace FreshCart.IService.Marketplace;
public interface IDeliveryConfigurationService
{
    /// <summary>Lists active delivery zones matching a postal code.</summary>
    /// <param name="postalCode">Postal Code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.DeliveryZone>> GetZonesByPostalCodeAsync(string postalCode, CancellationToken cancellationToken = default);

    /// <summary>Lists zones configured for a shop branch after verifying shop management.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.DeliveryZone>> GetZonesForManagementAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Creates one delivery zone for a managed branch.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.DeliveryZone> CreateZoneAsync(Guid shopId, Guid branchId, DTOs.Marketplace.DeliveryZoneInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one delivery zone after verifying its branch belongs to a managed shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="zoneId">Zone Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.DeliveryZone> UpdateZoneAsync(Guid shopId, Guid branchId, Guid zoneId, DTOs.Marketplace.DeliveryZoneInput request, Guid actorUserId, CancellationToken cancellationToken = default);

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
    Task<IReadOnlyList<Entities.Marketplace.DeliverySlot>> GetSlotsAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists available delivery windows and remaining capacity for the requested branch and date.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="deliveryDate">Delivery Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.DeliverySlotAvailability>> GetAvailableSlotsAsync(Guid branchId, DateOnly deliveryDate, CancellationToken cancellationToken = default);

    /// <summary>Creates one recurring delivery slot template.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.DeliverySlot> CreateSlotAsync(Guid shopId, Guid branchId, DTOs.Marketplace.DeliverySlotInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one recurring delivery slot template.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="slotId">Slot Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.DeliverySlot> UpdateSlotAsync(Guid shopId, Guid branchId, Guid slotId, DTOs.Marketplace.DeliverySlotInput request, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one delivery slot template.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="slotId">Slot Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task DeleteSlotAsync(Guid shopId, Guid branchId, Guid slotId, Guid actorUserId, CancellationToken cancellationToken = default);
}
