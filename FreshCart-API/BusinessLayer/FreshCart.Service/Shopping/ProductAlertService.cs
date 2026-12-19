using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using System.Data;
using System.Globalization;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Shopping;

namespace FreshCart.Service.Shopping;

public sealed class ProductAlertService(ICoreServices coreServices, IProductAlertRepository alerts, IErrorLocalizer localizer) : ServiceBase(coreServices), IProductAlertService
{
    public async Task<IReadOnlyList<DTOs.Shopping.ProductAlert>> GetMineAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return Mapper.Map<IReadOnlyList<Entities.Shopping.ProductAlert>, IReadOnlyList<DTOs.Shopping.ProductAlert>>(await alerts.GetMineAsync(unitOfWork, userId));
    }

    public async Task DeleteAsync(Guid userId, Guid variantId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            await alerts.DeleteAsync(unitOfWork, userId, variantId);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task DeleteAllAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        try
        {
            await alerts.DeleteAllAsync(unitOfWork, userId);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task SetAsync(Guid userId, Guid variantId, DTOs.Shopping.ProductAlertInput request)
    {
        if (!request.StockAlert && !request.PriceAlert)
        {
            await DeleteAsync(userId, variantId);

            return;
        }

        Guard.ThrowIf<ValidationAppException>(!request.PriceAlert && request.TargetPrice.HasValue || request.TargetPrice is < 0 || request.TargetPrice.HasValue && decimal.Round(request.TargetPrice.Value, 2) != request.TargetPrice.Value, AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            var existing = await alerts.GetMineAsync(unitOfWork, userId);
            var state = Guard.Found(await alerts.GetStateAsync(unitOfWork, variantId));
            Guard.ThrowIfNot<NotFoundAppException>(state.IsPublic, AppErrorCodes.NotFound);

            var saved = existing.SingleOrDefault(row => row.ProductVariantId == variantId);
            Guard.ThrowIf<ValidationAppException>(request.TargetPrice >= state.CurrentPrice && (saved?.TargetPrice != request.TargetPrice || !string.Equals(saved?.LastCurrencyCode, state.CurrencyCode, StringComparison.OrdinalIgnoreCase)), AppErrorCodes.ProductAlertTargetInvalid);

            Guard.ThrowIf<ConflictAppException>(saved is null && existing.Count >= ProductAlertPolicy.MaximumSubscriptions, AppErrorCodes.ProductAlertLimit);

            state.Id = saved?.Id ?? unitOfWork.GeneratePrimaryKey();
            state.UserId = userId;
            state.StockAlert = request.StockAlert;
            state.PriceAlert = request.PriceAlert;
            state.TargetPrice = request.TargetPrice;
            state.LastPrice = state.CurrentPrice;
            state.LastAvailable = state.IsAvailable;
            state.LastCurrencyCode = state.CurrencyCode;

            if (saved is null)
            {
                await alerts.CreateAsync(unitOfWork, state);
            }
            else
            {
                await alerts.UpdateAsync(unitOfWork, state);
            }

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<bool> ProcessNextAsync()
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);

        try
        {
            var now = Clock.GetUtcNow().UtcDateTime;
            var alert = await alerts.GetDueAsync(unitOfWork, now);
            if (alert is null)
            {
                await unitOfWork.Save();

                return false;
            }

            var stock = alert.StockAlert && !alert.LastAvailable && alert.IsAvailable;
            var price = alert.PriceAlert && alert.IsPublic && string.Equals(alert.CurrencyCode, alert.LastCurrencyCode, StringComparison.OrdinalIgnoreCase) && (alert.TargetPrice.HasValue ? alert.CurrentPrice <= alert.TargetPrice.Value && alert.LastPrice > alert.TargetPrice.Value : alert.CurrentPrice < alert.LastPrice);
            DateTime? sent = null;
            var cooling = alert.LastNotifiedOn.HasValue && alert.LastNotifiedOn.Value.AddHours(ProductAlertPolicy.CooldownHours) > now;
            if ((stock || price) && !cooling)
            {
                var parts = new List<string>();
                var pack = string.Format(CultureInfo.InvariantCulture, "{0:0.###} {1}", alert.UnitQuantity, alert.UnitName);
                if (stock)
                {
                    parts.Add(string.Format(CultureInfo.InvariantCulture, localizer.GetMessage(ProductAlertPolicy.StockMessage), alert.ProductName, pack));
                }

                if (price)
                {
                    parts.Add(string.Format(CultureInfo.InvariantCulture, localizer.GetMessage(ProductAlertPolicy.PriceMessage), alert.ProductName, pack, alert.CurrencyCode, alert.CurrentPrice));
                }

                await alerts.NotifyAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), alert, localizer.GetMessage(ProductAlertPolicy.Title), string.Join(" ", parts));
                sent = now;
            }

            if (!(stock && cooling))
            {
                alert.LastAvailable = alert.IsAvailable;
            }

            if (alert.IsPublic && string.Equals(alert.CurrencyCode, alert.LastCurrencyCode, StringComparison.OrdinalIgnoreCase) && !(price && cooling))
            {
                alert.LastPrice = alert.CurrentPrice;
            }

            await alerts.ObserveAsync(unitOfWork, alert, now.AddMinutes(ProductAlertPolicy.CheckMinutes), sent);

            await unitOfWork.Save();

            return true;
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }
}
