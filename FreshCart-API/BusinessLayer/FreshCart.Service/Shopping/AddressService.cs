using System.Data;
using FreshCart.Service.Common;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Shopping;
using FreshCart.Common.Contracts;

namespace FreshCart.Service.Shopping;

public sealed class AddressService(ICoreServices coreServices, IAddressRepository addresses) : ServiceBase(coreServices), IAddressService
{
    public async Task<IReadOnlyList<DTOs.Shopping.Address>> GetAllAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<Entities.Shopping.Address>, IReadOnlyList<DTOs.Shopping.Address>>(await addresses.GetAllAsync(unitOfWork, userId));
    }

    public async Task<DTOs.Shopping.Address> GetByIdAsync(Guid userId, Guid addressId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<Entities.Shopping.Address, DTOs.Shopping.Address>(await GetByIdAsync(unitOfWork, userId, addressId));
    }

    public async Task<DTOs.Shopping.Address> CreateAsync(Guid userId, DTOs.Shopping.AddressInput request)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var existing = await addresses.GetAllAsync(unitOfWork, userId);
            var addressId = unitOfWork.GeneratePrimaryKey();
            Normalise(request);

            await addresses.CreateAsync(unitOfWork, addressId, userId, request);
            if (request.IsDefault || existing.Count == 0)
            {
                await addresses.SetDefaultAsync(unitOfWork, userId, addressId);
            }

            var created = await GetByIdAsync(unitOfWork, userId, addressId);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Address, DTOs.Shopping.Address>(created);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Shopping.Address> UpdateAsync(Guid userId, Guid addressId, DTOs.Shopping.AddressInput request)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var existing = await GetByIdAsync(unitOfWork, userId, addressId);
            Normalise(request);

            await addresses.UpdateAsync(unitOfWork, userId, addressId, request);
            if (request.IsDefault && !existing.IsDefault)
            {
                await addresses.SetDefaultAsync(unitOfWork, userId, addressId);
            }

            var updated = await GetByIdAsync(unitOfWork, userId, addressId);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Address, DTOs.Shopping.Address>(updated);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAsync(Guid userId, Guid addressId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            var existing = await GetByIdAsync(unitOfWork, userId, addressId);

            Guard.ThrowIfNot<NotFoundAppException>(await addresses.SoftDeleteAsync(unitOfWork, userId, addressId), AppErrorCodes.NotFound);

            if (existing.IsDefault)
            {
                var nextDefault = (await addresses.GetAllAsync(unitOfWork, userId)).FirstOrDefault();
                if (nextDefault is not null)
                {
                    await addresses.SetDefaultAsync(unitOfWork, userId, nextDefault.Id);
                }
            }

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Shopping.Address> SetDefaultAsync(Guid userId, Guid addressId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();
        try
        {
            Guard.ThrowIfNot<NotFoundAppException>(await addresses.SetDefaultAsync(unitOfWork, userId, addressId), AppErrorCodes.NotFound);

            var address = await GetByIdAsync(unitOfWork, userId, addressId);

            await unitOfWork.Save();

            return Mapper.Map<Entities.Shopping.Address, DTOs.Shopping.Address>(address);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    /// <summary>Reads one of the user's addresses or raises not found.</summary>
    /// <param name="unitOfWork">Connection and transaction of the calling operation.</param>
    /// <param name="userId">Owner of the address.</param>
    /// <param name="addressId">Address to read.</param>
    /// <returns>The address.</returns>
    private async Task<Entities.Shopping.Address> GetByIdAsync(IUnitOfWork unitOfWork, Guid userId, Guid addressId)
    {
        return Guard.Found(await addresses.GetByIdAsync(unitOfWork, userId, addressId));
    }

    /// <summary>Trims address text and turns blank optional fields into null.</summary>
    /// <param name="request">Address input to normalise in place.</param>
    private static void Normalise(DTOs.Shopping.AddressInput request)
    {
        request.Label = request.Label.Trim();
        request.RecipientName = request.RecipientName.Trim();
        request.Phone = request.Phone.Trim();
        request.AddressLine = request.AddressLine.Trim();
        request.City = request.City.Trim();
        request.PostalCode = request.PostalCode.Trim();
        request.StateCode = string.IsNullOrWhiteSpace(request.StateCode) ? null : request.StateCode.Trim();
        request.DeliveryInstructions = string.IsNullOrWhiteSpace(request.DeliveryInstructions) ? null : request.DeliveryInstructions.Trim();
    }

    public async Task<PageResult<DTOs.Shopping.Address>> GetPageAsync(Guid userId, SortablePageRequest request)
    {
        var page = PageArguments.From(request, ListSortKeys.Addresses);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await addresses.GetPageAsync(unitOfWork, userId, page);

        return rows.Map(row => Mapper.Map<DTOs.Shopping.Address>(row));
    }
}
