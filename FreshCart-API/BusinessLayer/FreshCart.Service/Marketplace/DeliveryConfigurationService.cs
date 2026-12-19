using FreshCart.Common.Contracts;
using System.Data;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Marketplace;
using FreshCart.Service.Common;

namespace FreshCart.Service.Marketplace;
public sealed class DeliveryConfigurationService(
    ICoreServices coreServices,
    IDeliveryConfigurationRepository delivery,
    IShopBranchRepository branches,
    IShopRepository shops) : ServiceBase(coreServices), IDeliveryConfigurationService
{
    public async Task<IReadOnlyList<DTOs.Marketplace.DeliveryZone>> GetZonesByPostalCodeAsync(string postalCode)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(postalCode), AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<DTOs.Marketplace.DeliveryZone>>(await delivery.GetZonesByPostalCodeAsync(unitOfWork, postalCode.Trim()));
    }

    public async Task<IReadOnlyList<DTOs.Marketplace.DeliveryZone>> GetZonesForManagementAsync(Guid shopId, Guid branchId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);

        return Mapper.Map<IReadOnlyList<DTOs.Marketplace.DeliveryZone>>(await delivery.GetZonesByBranchAsync(unitOfWork, branchId));
    }

    public async Task<DTOs.Marketplace.DeliveryZone> CreateZoneAsync(Guid shopId, Guid branchId, DTOs.Marketplace.DeliveryZoneInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);
            ValidateZone(request);

            var result = await CreateDeliveryZoneAndReadAsync(unitOfWork, BuildDeliveryZone(request, unitOfWork.GeneratePrimaryKey(), branchId), actorUserId);

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Marketplace.DeliveryZone>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Marketplace.DeliveryZone> UpdateZoneAsync(Guid shopId, Guid branchId, Guid zoneId, DTOs.Marketplace.DeliveryZoneInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);
            ValidateZone(request);

            var result = Guard.Found(await UpdateDeliveryZoneAndReadAsync(unitOfWork, BuildDeliveryZone(request, zoneId, branchId), actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Marketplace.DeliveryZone>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteZoneAsync(Guid shopId, Guid branchId, Guid zoneId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);

            Guard.ThrowIfNot<NotFoundAppException>(await delivery.SoftDeleteZoneAsync(unitOfWork, branchId, zoneId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<IReadOnlyList<DTOs.Marketplace.DeliverySlot>> GetSlotsAsync(Guid shopId, Guid branchId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);

        return Mapper.Map<IReadOnlyList<DTOs.Marketplace.DeliverySlot>>(await delivery.GetSlotsByBranchAsync(unitOfWork, branchId));
    }

    public async Task<IReadOnlyList<DTOs.Marketplace.DeliverySlotAvailability>> GetAvailableSlotsAsync(Guid branchId, DateOnly deliveryDate)
    {
        var today = DateOnly.FromDateTime(Clock.GetUtcNow().UtcDateTime);
        Guard.ThrowIf<ValidationAppException>(branchId == Guid.Empty || deliveryDate < today || deliveryDate > today.AddDays(DeliveryPolicy.MaximumAdvanceDays), AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<DTOs.Marketplace.DeliverySlotAvailability>>(await delivery.GetAvailableSlotsAsync(unitOfWork, branchId, deliveryDate));
    }

    public async Task<DTOs.Marketplace.DeliverySlot> CreateSlotAsync(Guid shopId, Guid branchId, DTOs.Marketplace.DeliverySlotInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);
            ValidateSlot(request);

            var result = await CreateDeliverySlotAndReadAsync(unitOfWork, BuildDeliverySlot(request, unitOfWork.GeneratePrimaryKey(), branchId), actorUserId);

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Marketplace.DeliverySlot>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Marketplace.DeliverySlot> UpdateSlotAsync(Guid shopId, Guid branchId, Guid slotId, DTOs.Marketplace.DeliverySlotInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);
            ValidateSlot(request);

            var result = Guard.Found(await UpdateDeliverySlotAndReadAsync(unitOfWork, BuildDeliverySlot(request, slotId, branchId), actorUserId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Marketplace.DeliverySlot>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteSlotAsync(Guid shopId, Guid branchId, Guid slotId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);

            Guard.ThrowIfNot<NotFoundAppException>(await delivery.SoftDeleteSlotAsync(unitOfWork, branchId, slotId, actorUserId), AppErrorCodes.NotFound);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Requires that the actor can manage the shop and the branch belongs to it.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="shopId">The shop being managed.</param>
    /// <param name="branchId">The branch being accessed.</param>
    /// <param name="actorUserId">The acting user.</param>
    private async Task EnsureBranchAccessAsync(IUnitOfWork unitOfWork, Guid shopId, Guid branchId, Guid actorUserId)
    {
        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);
        Guard.ThrowIf<NotFoundAppException>(await branches.GetByIdAsync(unitOfWork, shopId, branchId) is null, AppErrorCodes.NotFound);
    }

    /// <summary>Checks the delivery zone request rules.</summary>
    /// <param name="request">The zone request.</param>
    private static void ValidateZone(DTOs.Marketplace.DeliveryZoneInput request)
    {
        Guard.ThrowIf<ValidationAppException>(string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.PostalCode) || request.DeliveryFee < 0 || request.MinimumOrder < 0, AppErrorCodes.Validation);
    }

    /// <summary>Checks the delivery slot request rules.</summary>
    /// <param name="request">The slot request.</param>
    private static void ValidateSlot(DTOs.Marketplace.DeliverySlotInput request)
    {
        Guard.ThrowIf<ValidationAppException>(request.StartsAt < TimeSpan.Zero || request.EndsAt <= request.StartsAt || request.EndsAt >= TimeSpan.FromDays(1) || request.Capacity <= 0, AppErrorCodes.Validation);
    }

    /// <summary>Maps a zone request to an entity.</summary>
    /// <param name="request">The zone request.</param>
    /// <param name="id">The zone identifier.</param>
    /// <param name="branchId">The owning branch.</param>
    /// <returns>The zone entity.</returns>
    private Entities.Marketplace.DeliveryZone BuildDeliveryZone(DTOs.Marketplace.DeliveryZoneInput request, Guid id, Guid branchId)
    {
        var entity = Mapper.Map<DTOs.Marketplace.DeliveryZoneInput, Entities.Marketplace.DeliveryZone>(request);
        entity.Id = id;
        entity.ShopBranchId = branchId;

        return entity;
    }

    /// <summary>Maps a slot request to an entity.</summary>
    /// <param name="request">The slot request.</param>
    /// <param name="id">The slot identifier.</param>
    /// <param name="branchId">The owning branch.</param>
    /// <returns>The slot entity.</returns>
    private Entities.Marketplace.DeliverySlot BuildDeliverySlot(DTOs.Marketplace.DeliverySlotInput request, Guid id, Guid branchId)
    {
        var entity = Mapper.Map<DTOs.Marketplace.DeliverySlotInput, Entities.Marketplace.DeliverySlot>(request);
        entity.Id = id;
        entity.ShopBranchId = branchId;

        return entity;
    }

    /// <summary>Creates a slot and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="slot">The slot to create.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The created slot.</returns>
    private async Task<Entities.Marketplace.DeliverySlot> CreateDeliverySlotAndReadAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliverySlot slot, Guid actorUserId)
    {
        var changed = await delivery.CreateSlotAsync(unitOfWork, slot, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await delivery.GetSlotByIdAsync(unitOfWork, slot.ShopBranchId, slot.Id));
    }

    /// <summary>Updates a slot and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="slot">The slot values to write.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The updated slot, or null when nothing changed.</returns>
    private async Task<Entities.Marketplace.DeliverySlot?> UpdateDeliverySlotAndReadAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliverySlot slot, Guid actorUserId)
    {
        Guard.Found(await delivery.GetSlotByIdAsync(unitOfWork, slot.ShopBranchId, slot.Id));

        var changed = await delivery.UpdateSlotAsync(unitOfWork, slot, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await delivery.GetSlotByIdAsync(unitOfWork, slot.ShopBranchId, slot.Id));
    }

    /// <summary>Creates a zone and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="zone">The zone to create.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The created zone.</returns>
    private async Task<Entities.Marketplace.DeliveryZone> CreateDeliveryZoneAndReadAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliveryZone zone, Guid actorUserId)
    {
        var changed = await delivery.CreateZoneAsync(unitOfWork, zone, actorUserId);
        Guard.ThrowIfNot<ConflictAppException>(changed, AppErrorCodes.Conflict);

        return Guard.Found(await delivery.GetZoneByIdAsync(unitOfWork, zone.ShopBranchId, zone.Id));
    }

    /// <summary>Updates a zone and reads it back inside the caller's unit of work.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="zone">The zone values to write.</param>
    /// <param name="actorUserId">The acting user.</param>
    /// <returns>The updated zone, or null when nothing changed.</returns>
    private async Task<Entities.Marketplace.DeliveryZone?> UpdateDeliveryZoneAndReadAsync(IUnitOfWork unitOfWork, Entities.Marketplace.DeliveryZone zone, Guid actorUserId)
    {
        Guard.Found(await delivery.GetZoneByIdAsync(unitOfWork, zone.ShopBranchId, zone.Id));

        var changed = await delivery.UpdateZoneAsync(unitOfWork, zone, actorUserId);
        if (!changed)
        {
            return null;
        }

        return Guard.Found(await delivery.GetZoneByIdAsync(unitOfWork, zone.ShopBranchId, zone.Id));
    }

    public async Task<PageResult<DTOs.Marketplace.DeliveryZone>> GetZonePageAsync(Guid shopId, Guid branchId, DTOs.Validation.ActivePageInput request, Guid actorUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.DeliveryZones);
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);

        var rows = await delivery.GetZonePageAsync(unitOfWork, page, branchId, request.IsActive);

        return rows.Map(row => Mapper.Map<DTOs.Marketplace.DeliveryZone>(row));
    }

    public async Task<PageResult<DTOs.Marketplace.DeliverySlot>> GetSlotPageAsync(Guid shopId, Guid branchId, DTOs.Validation.ActivePageInput request, Guid actorUserId)
    {
        var page = PageArguments.From(request, ListSortKeys.DeliverySlots);
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);

        var rows = await delivery.GetSlotPageAsync(unitOfWork, page, branchId, request.IsActive);

        return rows.Map(row => Mapper.Map<DTOs.Marketplace.DeliverySlot>(row));
    }
}
