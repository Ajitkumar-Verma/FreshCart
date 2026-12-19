using System.Data;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Auditing;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Shopping;
using FreshCart.Common.Contracts;

namespace FreshCart.Service.Shopping;

public sealed class LoyaltyService(
    ICoreServices coreServices,
    ILoyaltyRepository ledger,
    IOrderRepository orders,
    IShopRepository shops,
    IAuditLogRepository audit,
    IErrorLocalizer localizer) : ServiceBase(coreServices), ILoyaltyService
{
    public async Task<int> GetAvailableAsync(Guid userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await GetAvailableAsync(unitOfWork, userId);
    }

    public async Task<int> GetAvailableAsync(IUnitOfWork unitOfWork, Guid userId)
    {
        return (int)Math.Clamp(await ledger.GetBalanceAsync(unitOfWork, userId), 0L, int.MaxValue);
    }

    public async Task<bool> IsShopEnabledAsync(Guid shopId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await IsShopEnabledAsync(unitOfWork, shopId);
    }

    public async Task<bool> IsShopEnabledAsync(IUnitOfWork unitOfWork, Guid shopId)
    {
        return (await ledger.GetShopAsync(unitOfWork, shopId))?.Enabled == true;
    }

    public async Task<DTOs.Shopping.LoyaltyWallet> GetWalletAsync(Guid userId)
    {
        // Each due order is reconciled and committed on its own before the wallet is read.
        foreach (var orderId in await GetDueOrderIdsAsync(userId))
        {
            await ReconcileAsync(orderId);
        }

        await using var unitOfWork = await InitialiseUnitOfWork();

        var balance = await ledger.GetBalanceAsync(unitOfWork, userId);
        var entries = await ledger.GetLedgerAsync(unitOfWork, userId);
        var walletEntries = new List<DTOs.Shopping.LoyaltyEntry>();
        foreach (var entry in entries)
        {
            var dto = Mapper.Map<DTOs.Shopping.LoyaltyEntry>(entry);
            dto.Description = localizer.GetMessage(entry.NoteCode);
            walletEntries.Add(dto);
        }

        return new DTOs.Shopping.LoyaltyWallet
        {
            Balance = balance,
            AvailablePoints = (int)Math.Clamp(balance, 0L, int.MaxValue),
            SpendPerPoint = LoyaltyPolicy.SpendPerPoint,
            RedemptionPercent = LoyaltyPolicy.RedemptionPercent,
            PointsExpire = false,
            Entries = walletEntries
        };
    }

    public async Task<DTOs.Shopping.LoyaltyShopSettings> GetShopAsync(Guid shopId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);

        var settings = await ledger.GetShopAsync(unitOfWork, shopId) ?? new Entities.Shopping.LoyaltyShopSettings();

        settings.CanEdit = await shops.CanManageMembershipsAsync(unitOfWork, shopId, actorUserId);

        return Mapper.Map<Entities.Shopping.LoyaltyShopSettings, DTOs.Shopping.LoyaltyShopSettings>(settings);
    }

    public async Task SetShopAsync(Guid shopId, DTOs.Shopping.LoyaltyParticipationInput request, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            Guard.ThrowIfNot<ValidationAppException>(request.Enabled.HasValue, AppErrorCodes.Validation);
            Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageMembershipsAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);

            if (await ledger.GetShopAsync(unitOfWork, shopId) is null)
            {
                await ledger.CreateShopAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), shopId, request.Enabled!.Value, actorUserId);
            }
            else
            {
                await ledger.UpdateShopAsync(unitOfWork, shopId, request.Enabled!.Value, actorUserId);
            }

            await audit.CreateAsync(unitOfWork, actorUserId, "Set loyalty participation", "Shop", shopId.ToString(), request.Enabled.Value ? "Shop opted into funding reward discounts." : "Shop disabled future reward participation.");

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task RegisterOrderAsync(IUnitOfWork unitOfWork, Guid userId, Guid orderId, string orderNumber, int points, bool eligible)
    {
        if (!eligible && points == 0)
        {
            return;
        }

        Guard.ThrowIf<ConflictAppException>(points < 0 || points > await GetAvailableAsync(unitOfWork, userId), AppErrorCodes.LoyaltyBalanceChanged);
        Guard.ThrowIf<ValidationAppException>(!eligible && points > 0, AppErrorCodes.LoyaltyNotEligible);

        if (points > 0)
        {
            await ledger.AppendAsync(unitOfWork, new Entities.Shopping.LoyaltyLedger
            {
                Id = unitOfWork.GeneratePrimaryKey(),
                UserId = userId,
                OrderId = orderId,
                OrderNumber = orderNumber,
                Kind = LoyaltyPolicy.Redeemed,
                Points = -points,
                NoteCode = LoyaltyPolicy.RedeemNote
            }, userId);
        }

        if (eligible || points > 0)
        {
            await ledger.TrackAsync(unitOfWork, unitOfWork.GeneratePrimaryKey(), orderId);
        }
    }

    public async Task ProcessDueAsync()
    {
        foreach (var orderId in await GetDueOrderIdsAsync(null))
        {
            await ReconcileAsync(orderId);
        }
    }

    public async Task ReconcileAsync(Guid orderId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await ReconcileAsync(unitOfWork, orderId);

            await unitOfWork.Save();
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task ReconcileAsync(IUnitOfWork unitOfWork, Guid orderId)
    {
        var order = Guard.Found(await orders.GetByIdAsync(unitOfWork, orderId, null));

        _ = await ledger.GetBalanceAsync(unitOfWork, order.UserId);

        var state = await ledger.GetOrderStateAsync(unitOfWork, orderId);
        if (state is null)
        {
            return;
        }

        var netPaid = Math.Max(0, state.CashPaid - state.CashRefunded);
        var eligibleSpend = Math.Max(0, Math.Min(order.Subtotal - order.DiscountAmount, netPaid - order.DeliveryFee));
        var earned = state.Eligible && state.AllDelivered && order.OrderStatus == OrderStatuses.Delivered && order.CurrencyCode == LoyaltyPolicy.Currency && state.CashPaid >= order.GrandTotal ? (long)decimal.Floor(eligibleSpend / LoyaltyPolicy.SpendPerPoint) : 0L;
        var redeemed = state.RedeemedPoints;
        var unused = (long)decimal.Floor(Math.Max(0, redeemed - Math.Min(redeemed, order.DiscountAmount)));
        var fraction = state.PrimaryPaid > 0 ? Math.Min(1m, state.CustomerRefunded / state.PrimaryPaid) : 0m;
        var returned = order.OrderStatus == OrderStatuses.Cancelled ? redeemed : Math.Min(redeemed, unused + (long)decimal.Floor((redeemed - unused) * fraction));

        if (earned != state.EarnedPosted)
        {
            await ledger.AppendAsync(unitOfWork, new Entities.Shopping.LoyaltyLedger
            {
                Id = unitOfWork.GeneratePrimaryKey(),
                UserId = state.UserId,
                OrderId = orderId,
                OrderNumber = order.OrderNumber,
                Kind = LoyaltyPolicy.EarnAdjustment,
                Points = checked((int)(earned - state.EarnedPosted)),
                NoteCode = LoyaltyPolicy.EarnNote
            }, null);
        }

        if (returned != state.ReturnedPosted)
        {
            await ledger.AppendAsync(unitOfWork, new Entities.Shopping.LoyaltyLedger
            {
                Id = unitOfWork.GeneratePrimaryKey(),
                UserId = state.UserId,
                OrderId = orderId,
                OrderNumber = order.OrderNumber,
                Kind = LoyaltyPolicy.RedemptionReturned,
                Points = checked((int)(returned - state.ReturnedPosted)),
                NoteCode = LoyaltyPolicy.ReturnNote
            }, null);
        }

        await ledger.SetNextCheckAsync(unitOfWork, orderId, Clock.GetUtcNow().UtcDateTime.AddMinutes(LoyaltyPolicy.CheckMinutes));
    }

    /// <summary>Lists orders whose reward points are due for reconciliation, in a read-only unit of work of its own.</summary>
    /// <param name="userId">Restricts the list to one customer, or null for every customer.</param>
    /// <returns>The ids of the orders due for reconciliation.</returns>
    private async Task<IReadOnlyList<Guid>> GetDueOrderIdsAsync(Guid? userId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await ledger.GetDueAsync(unitOfWork, Clock.GetUtcNow().UtcDateTime, userId);
    }

    public async Task<PageResult<DTOs.Shopping.LoyaltyEntry>> GetLedgerPageAsync(Guid userId, DTOs.Shopping.LoyaltyLedgerPageInput request)
    {
        var page = PageArguments.From(request, ListSortKeys.LoyaltyLedger);
        var entryType = Guard.OptionalTrimmed(request.Type)?.ToLowerInvariant();
        Guard.ThrowIf<ValidationAppException>(entryType is not null && !LoyaltyEntryTypes.All.Contains(entryType), AppErrorCodes.Validation);

        await using var unitOfWork = await InitialiseUnitOfWork();

        var rows = await ledger.GetLedgerPageAsync(unitOfWork, userId, page, entryType);

        return rows.Map(entry =>
        {
            var dto = Mapper.Map<DTOs.Shopping.LoyaltyEntry>(entry);
            dto.Description = localizer.GetMessage(entry.NoteCode);

            return dto;
        });
    }
}
