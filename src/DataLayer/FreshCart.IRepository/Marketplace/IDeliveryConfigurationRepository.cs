using FreshCart.Common.Marketplace;

namespace FreshCart.IRepository.Marketplace;
public interface IDeliveryConfigurationRepository
{
    /// <summary>Returns active zones for a postal code.</summary>
    /// <param name="postalCode">Postal Code.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DeliveryZone>> GetZonesByPostalCodeAsync(string postalCode, CancellationToken cancellationToken = default);

    /// <summary>Returns zones for a branch.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DeliveryZone>> GetZonesByBranchAsync(Guid branchId, CancellationToken cancellationToken = default);

    /// <summary>Finds one zone for a branch.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="zoneId">Zone Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DeliveryZone?> GetZoneByIdAsync(Guid branchId, Guid zoneId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one delivery zone row.</summary>
    /// <param name="zone">Zone.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DeliveryZone> CreateZoneAsync(DeliveryZone zone, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one delivery zone row.</summary>
    /// <param name="zone">Zone.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DeliveryZone?> UpdateZoneAsync(DeliveryZone zone, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one delivery zone row.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="zoneId">Zone Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> SoftDeleteZoneAsync(Guid branchId, Guid zoneId, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Lists slot templates for one branch.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DeliverySlot>> GetSlotsByBranchAsync(Guid branchId, CancellationToken cancellationToken = default);

    /// <summary>Reads delivery windows and remaining capacity for the requested branch and date.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="deliveryDate">Delivery Date.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<DeliverySlotAvailability>> GetAvailableSlotsAsync(Guid branchId, DateOnly deliveryDate, CancellationToken cancellationToken = default);

    /// <summary>Finds one slot template for a branch.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="slotId">Slot Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DeliverySlot?> GetSlotByIdAsync(Guid branchId, Guid slotId, CancellationToken cancellationToken = default);

    /// <summary>Inserts one slot template row.</summary>
    /// <param name="slot">Slot.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DeliverySlot> CreateSlotAsync(DeliverySlot slot, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Updates one slot template row.</summary>
    /// <param name="slot">Slot.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<DeliverySlot?> UpdateSlotAsync(DeliverySlot slot, Guid actorUserId, CancellationToken cancellationToken = default);

    /// <summary>Soft-deletes one slot template row.</summary>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="slotId">Slot Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <param name="cancellationToken">Cancels the operation.</param>
    /// <returns>The operation result.</returns>
    Task<bool> SoftDeleteSlotAsync(Guid branchId, Guid slotId, Guid actorUserId, CancellationToken cancellationToken = default);
}
