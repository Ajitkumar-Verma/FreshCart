using System.Data;
using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using FreshCart.Common.Validation;
using AutoMapper;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Constants;
using FreshCart.Common.Marketplace;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Marketplace;
using FreshCart.IService.Marketplace;

namespace FreshCart.Service.Marketplace;
public sealed class DeliveryConfigurationService(
    IDeliveryConfigurationRepository delivery,
    IShopBranchRepository branches,
    IShopRepository shops,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), IDeliveryConfigurationService
{
    public async Task<IReadOnlyList<Entities.Marketplace.DeliveryZone>> GetZonesByPostalCodeAsync(string postalCode, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (string.IsNullOrWhiteSpace(postalCode))
            throw new ValidationAppException();

        return await delivery.GetZonesByPostalCodeAsync(postalCode.Trim(), cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Marketplace.DeliveryZone>> GetZonesForManagementAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureBranchAccessAsync(shopId, branchId, actorUserId, cancellationToken);

        return await delivery.GetZonesByBranchAsync(branchId, cancellationToken);
    }

    public async Task<Entities.Marketplace.DeliveryZone> CreateZoneAsync(Guid shopId, Guid branchId, DTOs.Marketplace.DeliveryZoneInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureBranchAccessAsync(shopId, branchId, actorUserId, cancellationToken);
        ValidateZone(request);

        return await CreateDeliveryZoneAndReadAsync(BuildDeliveryZone(request, UnitOfWork.GeneratePrimaryKey(), branchId), actorUserId, cancellationToken);
    }

    public async Task<Entities.Marketplace.DeliveryZone> UpdateZoneAsync(Guid shopId, Guid branchId, Guid zoneId, DTOs.Marketplace.DeliveryZoneInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureBranchAccessAsync(shopId, branchId, actorUserId, cancellationToken);
        ValidateZone(request);

        return await UpdateDeliveryZoneAndReadAsync(BuildDeliveryZone(request, zoneId, branchId), actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteZoneAsync(Guid shopId, Guid branchId, Guid zoneId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureBranchAccessAsync(shopId, branchId, actorUserId, cancellationToken);
        if (!await delivery.SoftDeleteZoneAsync(branchId, zoneId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    public async Task<IReadOnlyList<Entities.Marketplace.DeliverySlot>> GetSlotsAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureBranchAccessAsync(shopId, branchId, actorUserId, cancellationToken);

        return await delivery.GetSlotsByBranchAsync(branchId, cancellationToken);
    }

    public async Task<IReadOnlyList<Entities.Marketplace.DeliverySlotAvailability>> GetAvailableSlotsAsync(Guid branchId, DateOnly deliveryDate, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (branchId == Guid.Empty || deliveryDate < today || deliveryDate > today.AddDays(DeliveryPolicy.MaximumAdvanceDays))
            throw new ValidationAppException();

        return await delivery.GetAvailableSlotsAsync(branchId, deliveryDate, cancellationToken);
    }

    public async Task<Entities.Marketplace.DeliverySlot> CreateSlotAsync(Guid shopId, Guid branchId, DTOs.Marketplace.DeliverySlotInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureBranchAccessAsync(shopId, branchId, actorUserId, cancellationToken);
        ValidateSlot(request);

        return await CreateDeliverySlotAndReadAsync(BuildDeliverySlot(request, UnitOfWork.GeneratePrimaryKey(), branchId), actorUserId, cancellationToken);
    }

    public async Task<Entities.Marketplace.DeliverySlot> UpdateSlotAsync(Guid shopId, Guid branchId, Guid slotId, DTOs.Marketplace.DeliverySlotInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureBranchAccessAsync(shopId, branchId, actorUserId, cancellationToken);
        ValidateSlot(request);

        return await UpdateDeliverySlotAndReadAsync(BuildDeliverySlot(request, slotId, branchId), actorUserId, cancellationToken) ?? throw new NotFoundAppException();
    }

    public async Task DeleteSlotAsync(Guid shopId, Guid branchId, Guid slotId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureBranchAccessAsync(shopId, branchId, actorUserId, cancellationToken);
        if (!await delivery.SoftDeleteSlotAsync(branchId, slotId, actorUserId, cancellationToken))
            throw new NotFoundAppException();
    }

    private async Task EnsureBranchAccessAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
        if (await branches.GetByIdAsync(shopId, branchId, cancellationToken)is null)
            throw new NotFoundAppException();
    }

    private static void ValidateZone(DTOs.Marketplace.DeliveryZoneInput request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.PostalCode) || request.DeliveryFee < 0 || request.MinimumOrder < 0)
            throw new ValidationAppException();
    }

    private static void ValidateSlot(DTOs.Marketplace.DeliverySlotInput request)
    {
        if (request.StartsAt < TimeSpan.Zero || request.EndsAt <= request.StartsAt || request.EndsAt >= TimeSpan.FromDays(1) || request.Capacity <= 0)
            throw new ValidationAppException();
    }

    private Entities.Marketplace.DeliveryZone BuildDeliveryZone(DTOs.Marketplace.DeliveryZoneInput request, Guid id, Guid branchId)
    {
        var entity = mapper.Map<DTOs.Marketplace.DeliveryZoneInput, Entities.Marketplace.DeliveryZone>(request);
        entity.Id = id;
        entity.ShopBranchId = branchId;

        return entity;
    }

    private Entities.Marketplace.DeliverySlot BuildDeliverySlot(DTOs.Marketplace.DeliverySlotInput request, Guid id, Guid branchId)
    {
        var entity = mapper.Map<DTOs.Marketplace.DeliverySlotInput, Entities.Marketplace.DeliverySlot>(request);
        entity.Id = id;
        entity.ShopBranchId = branchId;

        return entity;
    }

    private async Task<Entities.Marketplace.DeliverySlot> CreateDeliverySlotAndReadAsync(Entities.Marketplace.DeliverySlot slot, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await delivery.CreateSlotAsync(slot, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Marketplace.DeliverySlot result = Guard.Found(await delivery.GetSlotByIdAsync(slot.ShopBranchId, slot.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Marketplace.DeliverySlot?> UpdateDeliverySlotAndReadAsync(Entities.Marketplace.DeliverySlot slot, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await delivery.GetSlotByIdAsync(slot.ShopBranchId, slot.Id, cancellationToken));

            var changed = await delivery.UpdateSlotAsync(slot, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Marketplace.DeliverySlot? result = Guard.Found(await delivery.GetSlotByIdAsync(slot.ShopBranchId, slot.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Marketplace.DeliveryZone> CreateDeliveryZoneAndReadAsync(Entities.Marketplace.DeliveryZone zone, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            var changed = await delivery.CreateZoneAsync(zone, actorUserId, cancellationToken);
            if (!changed)
            {
                throw new ConflictAppException();
            }

            Entities.Marketplace.DeliveryZone result = Guard.Found(await delivery.GetZoneByIdAsync(zone.ShopBranchId, zone.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }

    private async Task<Entities.Marketplace.DeliveryZone?> UpdateDeliveryZoneAndReadAsync(Entities.Marketplace.DeliveryZone zone, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;

        if (ownsTransaction)
        {
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        }

        try
        {
            _ = Guard.Found(await delivery.GetZoneByIdAsync(zone.ShopBranchId, zone.Id, cancellationToken));

            var changed = await delivery.UpdateZoneAsync(zone, actorUserId, cancellationToken);
            if (!changed)
            {
                if (ownsTransaction)
                {
                    await UnitOfWork.Save(cancellationToken);
                }

                return null;
            }

            Entities.Marketplace.DeliveryZone? result = Guard.Found(await delivery.GetZoneByIdAsync(zone.ShopBranchId, zone.Id, cancellationToken));

            if (ownsTransaction)
            {
                await UnitOfWork.Save(cancellationToken);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                await UnitOfWork.Rollback();
            }

            throw;
        }
    }
}
