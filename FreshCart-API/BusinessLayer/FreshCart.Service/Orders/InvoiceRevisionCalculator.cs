using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;

namespace FreshCart.Service.Orders;
internal static class InvoiceRevisionCalculator
{
    public static void Replace(Entities.Orders.OrderDocument document, Guid shipmentId, Guid itemId, Entities.Orders.SubstitutionProposal proposal, Entities.Tax.ProductTaxSettings settings, DateTime issuedAtUtc)
    {
        var shipment = document.Shipments.Single(entry => entry.ShopOrderId == shipmentId);
        var item = shipment.Items.Single(entry => entry.Id == itemId);
        var tax = document.Tax?.Shipments.Single(entry => entry.ShopId == shipment.ShopId) ?? throw new ConflictAppException();
        var oldVariantId = item.ProductVariantId;
        var line = tax.Items.Single(entry => entry.ProductVariantId == oldVariantId);
        item.ProductVariantId = proposal.ProductVariantId;
        if (oldVariantId != proposal.ProductVariantId)
        {
            item.ProductId = null;
            item.ImageUrl = null;
        }

        item.ProductName = proposal.ProductName;
        item.UnitName = proposal.UnitName;
        item.UnitPrice = proposal.UnitPrice;
        item.Quantity = proposal.Quantity;
        item.LineTotal = Round(item.Quantity * item.UnitPrice);
        if (item.LineTotal > 9999999999.99m)
            throw new ValidationAppException();
        if (oldVariantId != proposal.ProductVariantId)
        {
            item.Origin = item.Season = item.Grade = item.StorageInstructions = item.CertificationName = item.CertificationReference = null;
            item.PackedOn = null;
        }

        line.ProductVariantId = proposal.ProductVariantId;
        line.ProductName = proposal.ProductName;
        line.GstRate = settings.GstRate;
        line.HsnCode = settings.HsnCode;
        line.IsConfigured = settings.IsConfigured;
        // Preserve the promised monetary line discount, capped at the revised line value.
        line.DiscountAmount = Math.Min(line.DiscountAmount, item.LineTotal);
        line.GrossAmount = item.LineTotal - line.DiscountAmount;
        if (settings.GstRate > 0 && (string.IsNullOrWhiteSpace(tax.Gstin) || string.IsNullOrWhiteSpace(tax.SupplyStateCode)))
            throw new ConflictAppException(AppErrorCodes.GstConfigurationMissing);
        line.TaxAmount = Round(line.GrossAmount * settings.GstRate / (100 + settings.GstRate));
        line.TaxableAmount = line.GrossAmount - line.TaxAmount;
        line.CgstAmount = line.SgstAmount = line.UtgstAmount = line.IgstAmount = 0;
        if (tax.SellerStateCode != tax.SupplyStateCode)
            line.IgstAmount = line.TaxAmount;
        else
        {
            line.CgstAmount = Round(line.TaxAmount / 2);
            if (GstPolicy.UsesUtgst(tax.SellerStateCode ?? ""))
                line.UtgstAmount = line.TaxAmount - line.CgstAmount;
            else
                line.SgstAmount = line.TaxAmount - line.CgstAmount;
        }

        Sum(tax, tax.Items.Append(tax.Delivery));
        shipment.Tax = tax;
        shipment.Subtotal = shipment.Items.Sum(entry => entry.LineTotal);
        shipment.DiscountAmount = tax.DiscountAmount;
        shipment.GrandTotal = tax.GrossAmount;
        Sum(document.Tax!, document.Tax!.Shipments);
        document.Totals.Subtotal = document.Shipments.Sum(entry => entry.Subtotal);
        document.Totals.DiscountAmount = document.Tax.DiscountAmount;
        document.Totals.GrandTotal = document.Tax.GrossAmount;
        if (document.Totals.GrandTotal > 9999999999.99m)
            throw new ValidationAppException();
        document.Totals.IncludedGstAmount = document.Tax.TaxAmount;
        document.RevisionNumber++;
        document.DocumentNumber = document.DocumentNumber.Split("-R")[0] + "-R" + document.RevisionNumber;
        document.IssuedAtUtc = issuedAtUtc;
        document.RevisionReason = oldVariantId == proposal.ProductVariantId ? $"Customer approved packed quantity of {proposal.Quantity} {proposal.UnitName} for {proposal.ProductName}." : $"Customer approved replacement of {proposal.OriginalProductName} with {proposal.ProductName}.";
    }

    private static decimal Round(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }

    private static void Sum(Entities.Tax.TaxAmounts target, IEnumerable<Entities.Tax.TaxAmounts> values)
    {
        var lines = values.ToArray();
        target.TaxableAmount = lines.Sum(line => line.TaxableAmount);
        target.CgstAmount = lines.Sum(line => line.CgstAmount);
        target.SgstAmount = lines.Sum(line => line.SgstAmount);
        target.UtgstAmount = lines.Sum(line => line.UtgstAmount);
        target.IgstAmount = lines.Sum(line => line.IgstAmount);
        target.TaxAmount = lines.Sum(line => line.TaxAmount);
        target.DiscountAmount = lines.Sum(line => line.DiscountAmount);
        target.GrossAmount = lines.Sum(line => line.GrossAmount);
    }
}
