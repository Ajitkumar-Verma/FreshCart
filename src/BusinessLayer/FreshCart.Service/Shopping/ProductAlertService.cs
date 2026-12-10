using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using System.Data;
using System.Globalization;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Shopping;

namespace FreshCart.Service.Shopping;
public sealed class ProductAlertService(IProductAlertRepository alerts, IUnitOfWork unitOfWork, IErrorLocalizer localizer) : IProductAlertService
{
    public Task<IReadOnlyList<Entities.Shopping.ProductAlert>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return alerts.GetMineAsync(userId, cancellationToken);
    }

    public Task DeleteAsync(Guid userId, Guid variantId, CancellationToken cancellationToken = default)
    {
        return alerts.DeleteAsync(userId, variantId, cancellationToken);
    }

    public Task DeleteAllAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return alerts.DeleteAllAsync(userId, cancellationToken);
    }

    public async Task SetAsync(Guid userId, Guid variantId, DTOs.Shopping.ProductAlertInput request, CancellationToken cancellationToken = default)
    {
        if (!request.StockAlert && !request.PriceAlert)
        {
            await DeleteAsync(userId, variantId, cancellationToken);

            return;
        }

        if (!request.PriceAlert && request.TargetPrice.HasValue || request.TargetPrice is < 0 || request.TargetPrice.HasValue && decimal.Round(request.TargetPrice.Value, 2) != request.TargetPrice.Value)
            throw new ValidationAppException();
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var existing = await alerts.GetMineAsync(userId, cancellationToken);

            var state = await alerts.GetStateAsync(variantId, cancellationToken) ?? throw new NotFoundAppException();
            if (!state.IsPublic)
                throw new NotFoundAppException();
            var saved = existing.SingleOrDefault(row => row.ProductVariantId == variantId);
            if (request.TargetPrice >= state.CurrentPrice && (saved?.TargetPrice != request.TargetPrice || !string.Equals(saved?.LastCurrencyCode, state.CurrencyCode, StringComparison.OrdinalIgnoreCase)))
                throw new ValidationAppException(AppErrorCodes.ProductAlertTargetInvalid);
            if (saved is null && existing.Count >= ProductAlertPolicy.MaximumSubscriptions)
                throw new ConflictAppException(AppErrorCodes.ProductAlertLimit);
            state.Id = saved?.Id ?? unitOfWork.CreatePrimaryKey();
            state.UserId = userId;
            state.StockAlert = request.StockAlert;
            state.PriceAlert = request.PriceAlert;
            state.TargetPrice = request.TargetPrice;
            state.LastPrice = state.CurrentPrice;
            state.LastAvailable = state.IsAvailable;
            state.LastCurrencyCode = state.CurrencyCode;
            if (saved is null)
                await alerts.CreateAsync(state, cancellationToken);
            else
                await alerts.UpdateAsync(state, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<bool> ProcessNextAsync(CancellationToken cancellationToken = default)
    {
        await unitOfWork.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var now = DateTime.UtcNow;
            var alert = await alerts.GetDueAsync(now, cancellationToken);
            if (alert is null)
            {
                await unitOfWork.CommitAsync(cancellationToken);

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
                    parts.Add(string.Format(CultureInfo.InvariantCulture, localizer.GetMessage(ProductAlertPolicy.StockMessage), alert.ProductName, pack));
                if (price)
                    parts.Add(string.Format(CultureInfo.InvariantCulture, localizer.GetMessage(ProductAlertPolicy.PriceMessage), alert.ProductName, pack, alert.CurrencyCode, alert.CurrentPrice));
                await alerts.NotifyAsync(unitOfWork.CreatePrimaryKey(), alert, localizer.GetMessage(ProductAlertPolicy.Title), string.Join(" ", parts), cancellationToken);
                sent = now;
            }

            if (!(stock && cooling))
                alert.LastAvailable = alert.IsAvailable;
            if (alert.IsPublic && string.Equals(alert.CurrencyCode, alert.LastCurrencyCode, StringComparison.OrdinalIgnoreCase) && !(price && cooling))
                alert.LastPrice = alert.CurrentPrice;
            await alerts.ObserveAsync(alert, now.AddMinutes(ProductAlertPolicy.CheckMinutes), sent, cancellationToken);
            await unitOfWork.CommitAsync(cancellationToken);

            return true;
        }
        catch
        {
            await unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}
