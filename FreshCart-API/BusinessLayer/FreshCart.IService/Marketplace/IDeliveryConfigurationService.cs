using FreshCart.Common.Contracts;
using DTOs = FreshCart.Common.Dto;
using FreshCart.Common.Marketplace;

namespace FreshCart.IService.Marketplace;
/// <summary>Reads and manages delivery zones and slots.</summary>
public interface IDeliveryConfigurationService
{
    /// <summary>Lists active delivery zones matching a postal code.</summary>
    /// <param name="postalCode">Postal Code.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Marketplace.DeliveryZone>> GetZonesByPostalCodeAsync(string postalCode);

    /// <summary>Lists zones configured for a shop branch after verifying shop management.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Marketplace.DeliveryZone>> GetZonesForManagementAsync(Guid shopId, Guid branchId, Guid actorUserId);

    /// <summary>Creates one delivery zone for a managed branch.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.DeliveryZone> CreateZoneAsync(Guid shopId, Guid branchId, DTOs.Marketplace.DeliveryZoneInput request, Guid actorUserId);

    /// <summary>Updates one delivery zone after verifying its branch belongs to a managed shop.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="zoneId">Zone Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.DeliveryZone> UpdateZoneAsync(Guid shopId, Guid branchId, Guid zoneId, DTOs.Marketplace.DeliveryZoneInput request, Guid actorUserId);

    /// <summary>Soft-deletes one delivery zone.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="zoneId">Zone Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteZoneAsync(Guid shopId, Guid branchId, Guid zoneId, Guid actorUserId);

    /// <summary>Lists active slot templates configured for a shop branch.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Marketplace.DeliverySlot>> GetSlotsAsync(Guid shopId, Guid branchId, Guid actorUserId);

    /// <summary>Lists available delivery windows and remaining capacity for the requested branch and date.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="deliveryDate">Delivery Date.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DTOs.Marketplace.DeliverySlotAvailability>> GetAvailableSlotsAsync(Guid branchId, DateOnly deliveryDate);

    /// <summary>Creates one recurring delivery slot template.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.DeliverySlot> CreateSlotAsync(Guid shopId, Guid branchId, DTOs.Marketplace.DeliverySlotInput request, Guid actorUserId);

    /// <summary>Updates one recurring delivery slot template.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="slotId">Slot Id.</param>
    /// <param name="request">Request.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task<DTOs.Marketplace.DeliverySlot> UpdateSlotAsync(Guid shopId, Guid branchId, Guid slotId, DTOs.Marketplace.DeliverySlotInput request, Guid actorUserId);

    /// <summary>Soft-deletes one delivery slot template.</summary>
    /// <param name="shopId">Shop Id.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="slotId">Slot Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>The operation result.</returns>
    Task DeleteSlotAsync(Guid shopId, Guid branchId, Guid slotId, Guid actorUserId);

    /// <summary>Pages the delivery zones of a managed branch with search, status filter and sorting.</summary>
    /// <param name="shopId">shopId.</param>
    /// <param name="branchId">branchId.</param>
    /// <param name="request">The validated-by-service page request.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The page of rows with the total number of matches.</returns>
    Task<PageResult<DTOs.Marketplace.DeliveryZone>> GetZonePageAsync(Guid shopId, Guid branchId, DTOs.Validation.ActivePageInput request, Guid actorUserId);

    /// <summary>Pages the delivery slots of a managed branch with search, status filter and sorting.</summary>
    /// <param name="shopId">shopId.</param>
    /// <param name="branchId">branchId.</param>
    /// <param name="request">The validated-by-service page request.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The page of rows with the total number of matches.</returns>
    Task<PageResult<DTOs.Marketplace.DeliverySlot>> GetSlotPageAsync(Guid shopId, Guid branchId, DTOs.Validation.ActivePageInput request, Guid actorUserId);
}
