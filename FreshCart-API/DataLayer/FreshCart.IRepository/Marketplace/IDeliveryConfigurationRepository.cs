using FreshCart.Common.Contracts;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;

namespace FreshCart.IRepository.Marketplace;
public interface IDeliveryConfigurationRepository
{
    /// <summary>Returns active zones for a postal code.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="postalCode">Postal Code.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.DeliveryZone>> GetZonesByPostalCodeAsync(IUnitOfWork unitOfWork, string postalCode);

    /// <summary>Returns zones for a branch.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.DeliveryZone>> GetZonesByBranchAsync(IUnitOfWork unitOfWork, Guid branchId);

    /// <summary>Finds one zone for a branch.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="zoneId">Zone Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.DeliveryZone?> GetZoneByIdAsync(IUnitOfWork unitOfWork, Guid branchId, Guid zoneId);

    /// <summary>Inserts one delivery zone row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="zone">Zone.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateZoneAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliveryZone zone, Guid actorUserId);

    /// <summary>Updates one delivery zone row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="zone">Zone.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateZoneAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliveryZone zone, Guid actorUserId);

    /// <summary>Soft-deletes one delivery zone row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="zoneId">Zone Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteZoneAsync(IUnitOfWork unitOfWork, Guid branchId, Guid zoneId, Guid actorUserId);

    /// <summary>Lists slot templates for one branch.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.DeliverySlot>> GetSlotsByBranchAsync(IUnitOfWork unitOfWork, Guid branchId);

    /// <summary>Reads delivery windows and remaining capacity for the requested branch and date.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="deliveryDate">Delivery Date.</param>
    /// <returns>The operation result.</returns>
    Task<IReadOnlyList<Entities.Marketplace.DeliverySlotAvailability>> GetAvailableSlotsAsync(IUnitOfWork unitOfWork, Guid branchId, DateOnly deliveryDate);

    /// <summary>Finds one slot template for a branch.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="slotId">Slot Id.</param>
    /// <returns>The operation result.</returns>
    Task<Entities.Marketplace.DeliverySlot?> GetSlotByIdAsync(IUnitOfWork unitOfWork, Guid branchId, Guid slotId);

    /// <summary>Inserts one slot template row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="slot">Slot.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> CreateSlotAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliverySlot slot, Guid actorUserId);

    /// <summary>Updates one slot template row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="slot">Slot.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> UpdateSlotAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliverySlot slot, Guid actorUserId);

    /// <summary>Soft-deletes one slot template row.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="branchId">Branch Id.</param>
    /// <param name="slotId">Slot Id.</param>
    /// <param name="actorUserId">Actor User Id.</param>
    /// <returns>True when the write succeeds; false when its ownership, state or concurrency predicate does not match.</returns>
    Task<bool> SoftDeleteSlotAsync(IUnitOfWork unitOfWork, Guid branchId, Guid slotId, Guid actorUserId);

    /// <summary>Returns one page of the delivery zones of a branch, searched by name or postal code.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <param name="branchId">branchId.</param>
    /// <param name="isActive">isActive.</param>
    /// <returns>The page rows with the total number of matches.</returns>
    Task<PageResult<Entities.Marketplace.DeliveryZonePageRecord>> GetZonePageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid branchId, bool? isActive);

    /// <summary>Returns one page of the delivery slots of a branch, searched by start or end time.</summary>
    /// <param name="unitOfWork">The unit of work whose connection and transaction the call joins.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <param name="branchId">branchId.</param>
    /// <param name="isActive">isActive.</param>
    /// <returns>The page rows with the total number of matches.</returns>
    Task<PageResult<Entities.Marketplace.DeliverySlotPageRecord>> GetSlotPageAsync(IUnitOfWork unitOfWork, PageArguments page, Guid branchId, bool? isActive);
}
