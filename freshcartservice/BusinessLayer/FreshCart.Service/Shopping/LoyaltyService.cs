using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using AutoMapper;
using System.Data;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Localization;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Auditing;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Orders;
using FreshCart.IRepository.Shopping;
using FreshCart.IService.Shopping;

namespace FreshCart.Service.Shopping;
public sealed class LoyaltyService(
    ILoyaltyRepository ledger,
    IOrderRepository orders,
    IShopRepository shops,
    IAuditLogRepository audit,
    IUnitOfWork unitOfWork,
    IErrorLocalizer localizer,
    IMapper mapper,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), ILoyaltyService
{
    public async Task<int> GetAvailableAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return (int)Math.Clamp(await ledger.GetBalanceAsync(userId, cancellationToken), 0L, int.MaxValue);
    }

    public async Task<bool> IsShopEnabledAsync(Guid shopId, CancellationToken cancellationToken = default)
    {
        return (await ledger.GetShopAsync(shopId, cancellationToken))?.Enabled == true;
    }

    public async Task<DTOs.Shopping.LoyaltyWallet> GetWalletAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        foreach (var orderId in await ledger.GetDueAsync(DateTime.UtcNow, userId, cancellationToken))
            await ReconcileAsync(orderId, cancellationToken);
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var balance = await ledger.GetBalanceAsync(userId, cancellationToken);

            var entries = await ledger.GetLedgerAsync(userId, cancellationToken);
            var walletEntries = new List<DTOs.Shopping.LoyaltyEntry>();
            foreach (var entry in entries)
            {
                var dto = mapper.Map<DTOs.Shopping.LoyaltyEntry>(entry);
                dto.Description = localizer.GetMessage(entry.NoteCode);
                walletEntries.Add(dto);
            }
            await UnitOfWork.Save(cancellationToken);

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
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<Entities.Shopping.LoyaltyShopSettings> GetShopAsync(Guid shopId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (!await shops.CanManageAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
        var settings = await ledger.GetShopAsync(shopId, cancellationToken) ?? new Entities.Shopping.LoyaltyShopSettings();

        settings.CanEdit = await shops.CanManageMembershipsAsync(shopId, actorUserId, cancellationToken);

        return settings;
    }

    public async Task SetShopAsync(Guid shopId, DTOs.Shopping.LoyaltyParticipationInput request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        if (!request.Enabled.HasValue)
            throw new ValidationAppException();
        if (!await shops.CanManageMembershipsAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            if (await ledger.GetShopAsync(shopId, cancellationToken)is null)
                await ledger.CreateShopAsync(UnitOfWork.GeneratePrimaryKey(), shopId, request.Enabled.Value, actorUserId, cancellationToken);
            else
                await ledger.UpdateShopAsync(shopId, request.Enabled.Value, actorUserId, cancellationToken);
            await audit.CreateAsync(actorUserId, "Set loyalty participation", "Shop", shopId.ToString(), request.Enabled.Value ? "Shop opted into funding reward discounts." : "Shop disabled future reward participation.", cancellationToken);
            await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task RegisterOrderAsync(Guid userId, Guid orderId, string orderNumber, int points, bool eligible, CancellationToken cancellationToken = default)
    {
        if (UnitOfWork.Transaction is null)
            throw new InvalidOperationException("Reward registration requires the checkout transaction.");
        if (!eligible && points == 0)
            return;
        if (points < 0 || points > await GetAvailableAsync(userId, cancellationToken))
            throw new ConflictAppException(AppErrorCodes.LoyaltyBalanceChanged);
        if (!eligible && points > 0)
            throw new ValidationAppException(AppErrorCodes.LoyaltyNotEligible);
        if (points > 0)
            await ledger.AppendAsync(new Entities.Shopping.LoyaltyLedger
            {
                Id = UnitOfWork.GeneratePrimaryKey(),
                UserId = userId,
                OrderId = orderId,
                OrderNumber = orderNumber,
                Kind = LoyaltyPolicy.Redeemed,
                Points = -points,
                NoteCode = LoyaltyPolicy.RedeemNote
            }, userId, cancellationToken);
        if (eligible || points > 0)
            await ledger.TrackAsync(UnitOfWork.GeneratePrimaryKey(), orderId, cancellationToken);
    }

    public async Task ProcessDueAsync(CancellationToken cancellationToken = default)
    {
        foreach (var orderId in await ledger.GetDueAsync(DateTime.UtcNow, null, cancellationToken))
            await ReconcileAsync(orderId, cancellationToken);
    }

    public async Task ReconcileAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var ownsTransaction = UnitOfWork.Transaction is null;
        if (ownsTransaction)
            await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var order = await orders.GetByIdAsync(orderId, null, cancellationToken) ?? throw new NotFoundAppException();

            _ = await ledger.GetBalanceAsync(order.UserId, cancellationToken);

            var state = await ledger.GetOrderStateAsync(orderId, cancellationToken);
            if (state is not null)
            {
                var netPaid = Math.Max(0, state.CashPaid - state.CashRefunded);
                var eligibleSpend = Math.Max(0, Math.Min(order.Subtotal - order.DiscountAmount, netPaid - order.DeliveryFee));
                var earned = state.Eligible && state.AllDelivered && order.OrderStatus == OrderStatuses.Delivered && order.CurrencyCode == LoyaltyPolicy.Currency && state.CashPaid >= order.GrandTotal ? (long)decimal.Floor(eligibleSpend / LoyaltyPolicy.SpendPerPoint) : 0L;
                var redeemed = state.RedeemedPoints;
                var unused = (long)decimal.Floor(Math.Max(0, redeemed - Math.Min(redeemed, order.DiscountAmount)));
                var fraction = state.PrimaryPaid > 0 ? Math.Min(1m, state.CustomerRefunded / state.PrimaryPaid) : 0m;
                var returned = order.OrderStatus == OrderStatuses.Cancelled ? redeemed : Math.Min(redeemed, unused + (long)decimal.Floor((redeemed - unused) * fraction));
                if (earned != state.EarnedPosted)
                    await ledger.AppendAsync(new Entities.Shopping.LoyaltyLedger
                    {
                        Id = UnitOfWork.GeneratePrimaryKey(),
                        UserId = state.UserId,
                        OrderId = orderId,
                        OrderNumber = order.OrderNumber,
                        Kind = LoyaltyPolicy.EarnAdjustment,
                        Points = checked((int)(earned - state.EarnedPosted)),
                        NoteCode = LoyaltyPolicy.EarnNote
                    }, null, cancellationToken);
                if (returned != state.ReturnedPosted)
                    await ledger.AppendAsync(new Entities.Shopping.LoyaltyLedger
                    {
                        Id = UnitOfWork.GeneratePrimaryKey(),
                        UserId = state.UserId,
                        OrderId = orderId,
                        OrderNumber = order.OrderNumber,
                        Kind = LoyaltyPolicy.RedemptionReturned,
                        Points = checked((int)(returned - state.ReturnedPosted)),
                        NoteCode = LoyaltyPolicy.ReturnNote
                    }, null, cancellationToken);
                await ledger.SetNextCheckAsync(orderId, DateTime.UtcNow.AddMinutes(LoyaltyPolicy.CheckMinutes), cancellationToken);
            }

            if (ownsTransaction)
                await UnitOfWork.Save(cancellationToken);
        }
        catch
        {
            if (ownsTransaction)
                await UnitOfWork.Rollback();
            throw;
        }
    }
}
