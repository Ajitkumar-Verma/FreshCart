using FreshCart.Service.Common;
using DTOs = FreshCart.Common.Dto;
using Entities = FreshCart.Common.Entities;
using System.Data;
using System.Text.RegularExpressions;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Persistence;
using FreshCart.Common.Validation;
using FreshCart.IRepository.Catalog;
using FreshCart.IRepository.Marketplace;
using FreshCart.IRepository.Tax;
using FreshCart.IService.Tax;

namespace FreshCart.Service.Tax;
public sealed class TaxService(
    ICoreServices coreServices,
    ITaxRepository taxes,
    IProductRepository products,
    IShopRepository shops,
    IShopBranchRepository branches
)
    : ServiceBase(coreServices), ITaxService
{
    public async Task<DTOs.Tax.ProductTaxSettings> GetProductAsync(Guid productId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureProductAccessAsync(unitOfWork, productId, actorUserId);

        var settings = await taxes.GetProductAsync(unitOfWork, productId) ?? new Entities.Tax.ProductTaxSettings
        {
            ProductId = productId
        };

        return Mapper.Map<DTOs.Tax.ProductTaxSettings>(settings);
    }

    public async Task<DTOs.Tax.ProductTaxSettings> SetProductAsync(Guid productId, DTOs.Tax.ProductTaxInput input, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureProductAccessAsync(unitOfWork, productId, actorUserId);

            var request = Mapper.Map<Entities.Tax.ProductTaxConfiguration>(input);
            request.HsnCode = string.IsNullOrWhiteSpace(request.HsnCode) ? null : request.HsnCode.Trim();
            ValidateRate(request.GstRate);
            Guard.ThrowIf<ValidationAppException>(request.GstRate > 0 && request.HsnCode is null || request.HsnCode is not null && !Regex.IsMatch(request.HsnCode, GstPolicy.HsnPattern), AppErrorCodes.GstSettingsInvalid);

            var existing = await taxes.GetProductAsync(unitOfWork, productId);
            if (existing is null)
            {
                await taxes.CreateProductAsync(unitOfWork, productId, request, actorUserId);
            }
            else
            {
                await taxes.UpdateProductAsync(unitOfWork, productId, request, actorUserId);
            }

            var result = Guard.Found(await taxes.GetProductAsync(unitOfWork, productId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Tax.ProductTaxSettings>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Tax.BranchTaxSettings> GetBranchAsync(Guid shopId, Guid branchId, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);

        var settings = await taxes.GetBranchAsync(unitOfWork, branchId) ?? new Entities.Tax.BranchTaxSettings
        {
            BranchId = branchId
        };

        return Mapper.Map<DTOs.Tax.BranchTaxSettings>(settings);
    }

    public async Task<DTOs.Tax.BranchTaxSettings> SetBranchAsync(Guid shopId, Guid branchId, DTOs.Tax.BranchTaxInput input, Guid actorUserId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork(IsolationLevel.Serializable);
        try
        {
            await EnsureBranchAccessAsync(unitOfWork, shopId, branchId, actorUserId);

            var request = Mapper.Map<Entities.Tax.BranchTaxConfiguration>(input);
            request.Gstin = string.IsNullOrWhiteSpace(request.Gstin) ? null : request.Gstin.Trim().ToUpperInvariant();
            request.DeliverySacCode = string.IsNullOrWhiteSpace(request.DeliverySacCode) ? null : request.DeliverySacCode.Trim();
            ValidateRate(request.DeliveryGstRate);
            Guard.ThrowIf<ValidationAppException>(request.Gstin is not null && (!Regex.IsMatch(request.Gstin, GstPolicy.GstinPattern) || !Regex.IsMatch(request.Gstin[..2], GstPolicy.StateCodePattern)) || request.DeliverySacCode is not null && !Regex.IsMatch(request.DeliverySacCode, GstPolicy.SacPattern) || request.DeliveryGstRate > 0 && (request.Gstin is null || request.DeliverySacCode is null), AppErrorCodes.GstSettingsInvalid);

            request.UseUtgst = request.Gstin is not null && GstPolicy.UsesUtgst(request.Gstin[..2]);

            var existing = await taxes.GetBranchAsync(unitOfWork, branchId);
            if (existing is null)
            {
                await taxes.CreateBranchAsync(unitOfWork, branchId, request, actorUserId);
            }
            else
            {
                await taxes.UpdateBranchAsync(unitOfWork, branchId, request, actorUserId);
            }

            var result = Guard.Found(await taxes.GetBranchAsync(unitOfWork, branchId));

            await unitOfWork.Save();

            return Mapper.Map<DTOs.Tax.BranchTaxSettings>(result);
        }
        catch
        {
            await unitOfWork.Rollback();
            throw;
        }
    }

    public async Task<DTOs.Tax.CheckoutTaxSummary> CalculateAsync(IReadOnlyList<DTOs.Tax.TaxShipmentInput> shipments, DTOs.Shopping.Address address, decimal discount, Guid? couponShopId)
    {
        await using var unitOfWork = await InitialiseUnitOfWork();

        return await CalculateAsync(unitOfWork, shipments, address, discount, couponShopId);
    }

    public async Task<DTOs.Tax.CheckoutTaxSummary> CalculateAsync(IUnitOfWork unitOfWork, IReadOnlyList<DTOs.Tax.TaxShipmentInput> shipments, DTOs.Shopping.Address address, decimal discount, Guid? couponShopId)
    {
        var eligible = shipments.Where(shipment => !couponShopId.HasValue || shipment.ShopId == couponShopId.Value).SelectMany(shipment => shipment.Items).ToArray();
        var eligibleSubtotal = eligible.Sum(item => Round(item.UnitPrice * item.Quantity));
        var remainingDiscount = discount;
        var remainingSubtotal = eligibleSubtotal;
        var result = new List<Entities.Tax.ShipmentTaxSummary>();
        foreach (var shipment in shipments)
        {
            var branch = await taxes.GetBranchAsync(unitOfWork, shipment.BranchId);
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
                var settings = await taxes.GetProductByVariantAsync(unitOfWork, item.ProductVariantId);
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

        return Mapper.Map<DTOs.Tax.CheckoutTaxSummary>(total);
    }

    /// <summary>Calculates the GST split of one line from its gross amount.</summary>
    /// <param name="amount">The line amount before discount, including GST.</param>
    /// <param name="discount">The discount applied to the line.</param>
    /// <param name="rate">The GST rate percentage.</param>
    /// <param name="branch">The supplying branch tax settings.</param>
    /// <param name="stateCode">The supply state code.</param>
    /// <param name="currency">The line currency code.</param>
    /// <returns>The tax line.</returns>
    private static Entities.Tax.OrderTaxLine CalculateLine(decimal amount, decimal discount, decimal rate, Entities.Tax.BranchTaxSettings? branch, string? stateCode, string currency)
    {
        var gross = Round(amount - discount);
        if (rate > 0)
        {
            Guard.ThrowIf<ConflictAppException>(branch?.Gstin is null || !string.Equals(currency, GstPolicy.CurrencyCode, StringComparison.OrdinalIgnoreCase), AppErrorCodes.GstConfigurationMissing);
            Guard.ThrowIf<ConflictAppException>(string.IsNullOrWhiteSpace(stateCode) || !Regex.IsMatch(stateCode, GstPolicy.StateCodePattern), AppErrorCodes.GstAddressStateRequired);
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
        {
            line.IgstAmount = tax;
        }
        else if (rate > 0)
        {
            line.CgstAmount = Round(tax / 2);
            if (branch!.UseUtgst)
            {
                line.UtgstAmount = tax - line.CgstAmount;
            }
            else
            {
                line.SgstAmount = tax - line.CgstAmount;
            }
        }

        return line;
    }

    /// <summary>Adds the amounts of the items to the target.</summary>
    /// <param name="target">The amounts that accumulate the totals.</param>
    /// <param name="items">The amounts to add.</param>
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

    /// <summary>Requires that the product exists and the actor can manage its shop memberships.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="productId">The product being accessed.</param>
    /// <param name="actorUserId">The acting user.</param>
    private async Task EnsureProductAccessAsync(IUnitOfWork unitOfWork, Guid productId, Guid actorUserId)
    {
        var shopId = await products.GetShopIdAsync(unitOfWork, productId);
        Guard.ThrowIf<NotFoundAppException>(shopId is null, AppErrorCodes.NotFound);

        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageMembershipsAsync(unitOfWork, shopId!.Value, actorUserId), AppErrorCodes.Forbidden);
    }

    /// <summary>Requires that the actor can manage the shop and the branch belongs to it.</summary>
    /// <param name="unitOfWork">The caller's unit of work.</param>
    /// <param name="shopId">The shop being managed.</param>
    /// <param name="branchId">The branch being accessed.</param>
    /// <param name="actorUserId">The acting user.</param>
    private async Task EnsureBranchAccessAsync(IUnitOfWork unitOfWork, Guid shopId, Guid branchId, Guid actorUserId)
    {
        Guard.ThrowIfNot<ForbiddenAppException>(await shops.CanManageMembershipsAsync(unitOfWork, shopId, actorUserId), AppErrorCodes.Forbidden);
        Guard.ThrowIf<NotFoundAppException>(await branches.GetByIdAsync(unitOfWork, shopId, branchId) is null, AppErrorCodes.NotFound);
    }

    /// <summary>Checks that the GST rate is within range and has at most two decimals.</summary>
    /// <param name="rate">The GST rate percentage.</param>
    private static void ValidateRate(decimal rate)
    {
        Guard.ThrowIf<ValidationAppException>(rate < 0 || rate > GstPolicy.MaximumRate || rate != Round(rate), AppErrorCodes.GstSettingsInvalid);
    }

    /// <summary>Rounds a money amount to two decimals, away from zero.</summary>
    /// <param name="amount">The amount to round.</param>
    /// <returns>The rounded amount.</returns>
    private static decimal Round(decimal amount)
    {
        return decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
    }
}
