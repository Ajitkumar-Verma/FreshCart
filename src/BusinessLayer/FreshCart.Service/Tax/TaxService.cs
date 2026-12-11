using Microsoft.Extensions.Configuration;
using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using System.Data;
using System.Text.RegularExpressions;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.IRepository.Catalog;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Tax;
using FreshCart.IService.Tax;

namespace FreshCart.Service.Tax;
public sealed class TaxService(
    ITaxRepository taxes,
    IProductRepository products,
    IShopRepository shops,
    IShopBranchRepository branches,
    IUnitOfWork unitOfWork,
    IConfiguration serviceConfiguration
)
    : BaseService(unitOfWork, serviceConfiguration), ITaxService
{
    public async Task<Entities.Tax.ProductTaxSettings> GetProductAsync(Guid productId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureProductAccessAsync(productId, actorUserId, cancellationToken);

        return await taxes.GetProductAsync(productId, cancellationToken) ?? new Entities.Tax.ProductTaxSettings
        {
            ProductId = productId
        };
    }

    public async Task<Entities.Tax.ProductTaxSettings> SetProductAsync(Guid productId, Entities.Tax.ProductTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureProductAccessAsync(productId, actorUserId, cancellationToken);
        request.HsnCode = string.IsNullOrWhiteSpace(request.HsnCode) ? null : request.HsnCode.Trim();
        ValidateRate(request.GstRate);
        if (request.GstRate > 0 && request.HsnCode is null || request.HsnCode is not null && !Regex.IsMatch(request.HsnCode, GstPolicy.HsnPattern))
            throw new ValidationAppException(AppErrorCodes.GstSettingsInvalid);
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var existing = await taxes.GetProductAsync(productId, cancellationToken);
            if (existing is null)
            {
                await taxes.CreateProductAsync(productId, request, actorUserId, cancellationToken);
            }
            else
            {
                await taxes.UpdateProductAsync(productId, request, actorUserId, cancellationToken);
            }

            var result = FreshCart.Common.Validation.Guard.Found(await taxes.GetProductAsync(productId, cancellationToken));
            await UnitOfWork.Save(cancellationToken);

            return result;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<Entities.Tax.BranchTaxSettings> GetBranchAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureBranchAccessAsync(shopId, branchId, actorUserId, cancellationToken);

        return await taxes.GetBranchAsync(branchId, cancellationToken) ?? new Entities.Tax.BranchTaxSettings
        {
            BranchId = branchId
        };
    }

    public async Task<Entities.Tax.BranchTaxSettings> SetBranchAsync(Guid shopId, Guid branchId, Entities.Tax.BranchTaxConfiguration request, Guid actorUserId, CancellationToken cancellationToken = default)
    {
        await InitialiseUnitOfWork(cancellationToken);

        await EnsureBranchAccessAsync(shopId, branchId, actorUserId, cancellationToken);
        request.Gstin = string.IsNullOrWhiteSpace(request.Gstin) ? null : request.Gstin.Trim().ToUpperInvariant();
        request.DeliverySacCode = string.IsNullOrWhiteSpace(request.DeliverySacCode) ? null : request.DeliverySacCode.Trim();
        ValidateRate(request.DeliveryGstRate);
        if (request.Gstin is not null && (!Regex.IsMatch(request.Gstin, GstPolicy.GstinPattern) || !Regex.IsMatch(request.Gstin[..2], GstPolicy.StateCodePattern)) || request.DeliverySacCode is not null && !Regex.IsMatch(request.DeliverySacCode, GstPolicy.SacPattern) || request.DeliveryGstRate > 0 && (request.Gstin is null || request.DeliverySacCode is null))
            throw new ValidationAppException(AppErrorCodes.GstSettingsInvalid);
        request.UseUtgst = request.Gstin is not null && GstPolicy.UsesUtgst(request.Gstin[..2]);
        await UnitOfWork.BeginAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            var existing = await taxes.GetBranchAsync(branchId, cancellationToken);
            if (existing is null)
            {
                await taxes.CreateBranchAsync(branchId, request, actorUserId, cancellationToken);
            }
            else
            {
                await taxes.UpdateBranchAsync(branchId, request, actorUserId, cancellationToken);
            }

            var result = FreshCart.Common.Validation.Guard.Found(await taxes.GetBranchAsync(branchId, cancellationToken));
            await UnitOfWork.Save(cancellationToken);

            return result;
        }
        catch
        {
            await UnitOfWork.Rollback();
            throw;
        }
    }

    public async Task<Entities.Tax.CheckoutTaxSummary> CalculateAsync(IReadOnlyList<DTOs.Tax.TaxShipmentInput> shipments, Entities.Shopping.Address address, decimal discount, Guid? couponShopId, CancellationToken cancellationToken = default)
    {
        var eligible = shipments.Where(shipment => !couponShopId.HasValue || shipment.ShopId == couponShopId.Value).SelectMany(shipment => shipment.Items).ToArray();
        var eligibleSubtotal = eligible.Sum(item => Round(item.UnitPrice * item.Quantity));
        var remainingDiscount = discount;
        var remainingSubtotal = eligibleSubtotal;
        var result = new List<Entities.Tax.ShipmentTaxSummary>();
        foreach (var shipment in shipments)
        {
            var branch = await taxes.GetBranchAsync(shipment.BranchId, cancellationToken);
            var summary = new Entities.Tax.ShipmentTaxSummary
            {
                ShopId = shipment.ShopId,
                BranchId = shipment.BranchId,
                Gstin = branch?.Gstin,
                SellerStateCode = branch?.Gstin?[..2],
                SupplyStateCode = address.StateCode,
                SellerStateName = GstStateNames.GetName(branch?.Gstin?[..2]),
                SupplyStateName = GstStateNames.GetName(address.StateCode)
            };
            var lines = new List<Entities.Tax.OrderTaxLine>();
            foreach (var item in shipment.Items)
            {
                var settings = await taxes.GetProductByVariantAsync(item.ProductVariantId, cancellationToken);
                var amount = Round(item.UnitPrice * item.Quantity);
                var itemDiscount = 0m;
                if ((!couponShopId.HasValue || couponShopId.Value == shipment.ShopId) && amount > 0 && remainingSubtotal > 0)
                {
                    itemDiscount = Math.Min(amount, Math.Min(remainingDiscount, amount == remainingSubtotal ? remainingDiscount : Round(remainingDiscount * amount / remainingSubtotal)));
                    remainingDiscount -= itemDiscount;
                    remainingSubtotal -= amount;
                }

                var line = CalculateLine(amount, itemDiscount, settings?.GstRate ?? 0, branch, address.StateCode, item.CurrencyCode);
                line.ProductVariantId = item.ProductVariantId;
                line.ProductName = item.ProductName;
                line.HsnCode = settings?.HsnCode;
                line.IsConfigured = settings is not null;
                lines.Add(line);
            }

            var currency = shipment.Items.First().CurrencyCode;
            var delivery = CalculateLine(shipment.DeliveryFee, 0, branch?.DeliveryGstRate ?? 0, branch, address.StateCode, currency);
            delivery.ProductName = GstPolicy.DeliveryLineName;
            delivery.HsnCode = branch?.DeliverySacCode;
            delivery.IsConfigured = shipment.DeliveryFee == 0 || branch is not null;
            summary.Items = lines;
            summary.Delivery = delivery;
            summary.IsConfigured = lines.All(item => item.IsConfigured) && delivery.IsConfigured;
            Sum(summary, lines.Append(delivery));
            result.Add(summary);
        }

        var total = new Entities.Tax.CheckoutTaxSummary
        {
            Shipments = result,
            IsConfigured = result.All(item => item.IsConfigured)
        };
        Sum(total, result);

        return total;
    }

    private static Entities.Tax.OrderTaxLine CalculateLine(decimal amount, decimal discount, decimal rate, Entities.Tax.BranchTaxSettings? branch, string? stateCode, string currency)
    {
        var gross = Round(amount - discount);
        if (rate > 0)
        {
            if (branch?.Gstin is null || !string.Equals(currency, GstPolicy.CurrencyCode, StringComparison.OrdinalIgnoreCase))
                throw new ConflictAppException(AppErrorCodes.GstConfigurationMissing);
            if (string.IsNullOrWhiteSpace(stateCode) || !Regex.IsMatch(stateCode, GstPolicy.StateCodePattern))
                throw new ConflictAppException(AppErrorCodes.GstAddressStateRequired);
        }

        var tax = rate > 0 ? Round(gross * rate / (GstPolicy.MaximumRate + rate)) : 0;
        var line = new Entities.Tax.OrderTaxLine
        {
            GstRate = rate,
            GrossAmount = gross,
            DiscountAmount = discount,
            TaxAmount = tax,
            TaxableAmount = gross - tax
        };
        if (rate > 0 && branch!.Gstin![..2] != stateCode)
            line.IgstAmount = tax;
        else if (rate > 0)
        {
            line.CgstAmount = Round(tax / 2);
            if (branch!.UseUtgst)
                line.UtgstAmount = tax - line.CgstAmount;
            else
                line.SgstAmount = tax - line.CgstAmount;
        }

        return line;
    }

    private static void Sum(Entities.Tax.TaxAmounts target, IEnumerable<Entities.Tax.TaxAmounts> items)
    {
        foreach (var item in items)
        {
            target.TaxableAmount += item.TaxableAmount;
            target.CgstAmount += item.CgstAmount;
            target.SgstAmount += item.SgstAmount;
            target.UtgstAmount += item.UtgstAmount;
            target.IgstAmount += item.IgstAmount;
            target.TaxAmount += item.TaxAmount;
            target.DiscountAmount += item.DiscountAmount;
            target.GrossAmount += item.GrossAmount;
        }
    }

    private async Task EnsureProductAccessAsync(Guid productId, Guid actorUserId, CancellationToken cancellationToken)
    {
        var shopId = await products.GetShopIdAsync(productId, cancellationToken) ?? throw new NotFoundAppException();
        if (!await shops.CanManageMembershipsAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
    }

    private async Task EnsureBranchAccessAsync(Guid shopId, Guid branchId, Guid actorUserId, CancellationToken cancellationToken)
    {
        if (!await shops.CanManageMembershipsAsync(shopId, actorUserId, cancellationToken))
            throw new ForbiddenAppException();
        if (await branches.GetByIdAsync(shopId, branchId, cancellationToken)is null)
            throw new NotFoundAppException();
    }

    private static void ValidateRate(decimal rate)
    {
        if (rate < 0 || rate > GstPolicy.MaximumRate || rate != Round(rate))
            throw new ValidationAppException(AppErrorCodes.GstSettingsInvalid);
    }

    private static decimal Round(decimal amount)
    {
        return decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
    }
}
