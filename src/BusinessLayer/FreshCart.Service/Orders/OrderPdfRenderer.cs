using FreshCart.Common.Constants;
using FreshCart.Common.Orders;
using FreshCart.Common.Localization;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;
using System.Globalization;

namespace FreshCart.Service.Orders;

internal static class OrderPdfRenderer
{
    private static readonly object FontLock = new();

    public static byte[] Render(OrderDocument purchase, IErrorLocalizer localizer)
    {
        lock (FontLock)
        {
            GlobalFontSettings.FontResolver ??= new OrderPdfFontResolver();
        }

        string Text(string key, params object?[] arguments) =>
            string.Format(CultureInfo.InvariantCulture, localizer.GetMessage(key), arguments);

        var document = new Document();
        document.Info.Title = Text(OrderDocumentMessages.Title) + " " + purchase.Totals.OrderNumber;
        var normal = document.Styles[StyleNames.Normal]!;
        normal.Font.Name = "Noto Sans";
        normal.Font.Size = 10;
        normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(6);
        var section = document.AddSection();
        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.LeftMargin = Unit.FromCentimeter(1.8);
        section.PageSetup.RightMargin = Unit.FromCentimeter(1.8);
        section.AddParagraph(Text(OrderDocumentMessages.Title), StyleNames.Heading1);
        section.AddParagraph(Text(OrderDocumentMessages.Order, purchase.Totals.OrderNumber));
        section.AddParagraph(Text(OrderDocumentMessages.Document, purchase.DocumentNumber));
        section.AddParagraph(Text(OrderDocumentMessages.Issued, purchase.IssuedAtUtc));
        if (purchase.RevisionNumber > 0)
        {
            section.AddParagraph($"Revised purchase invoice · revision {purchase.RevisionNumber}");
            section.AddParagraph(purchase.RevisionReason ?? string.Empty);
        }
        if (purchase.HistoricalDetailsAvailable)
        {
            section.AddParagraph(Text(OrderDocumentMessages.Purchaser, purchase.CustomerName, purchase.CustomerEmail));
            var address = purchase.DeliveryAddress!;
            section.AddParagraph(Text(OrderDocumentMessages.Recipient, address.RecipientName, address.Phone));
            section.AddParagraph(Text(OrderDocumentMessages.Address, address.AddressLine, address.City, address.PostalCode));
            if (!string.IsNullOrWhiteSpace(address.DeliveryInstructions))
                section.AddParagraph($"Delivery instructions: {address.DeliveryInstructions}");
        }
        else
        {
            section.AddParagraph(Text(OrderDocumentMessages.Legacy));
        }

        foreach (var shipment in purchase.Shipments)
        {
            section.AddParagraph(shipment.ShopName ?? Text(OrderDocumentMessages.Shop, shipment.ShopId), StyleNames.Heading2);
            section.AddParagraph(Text(OrderDocumentMessages.Branch, shipment.BranchName ?? Text(OrderDocumentMessages.Unavailable)));
            if (shipment.DispatchAddress is not null)
                section.AddParagraph(shipment.DispatchAddress);
            section.AddParagraph(Text(OrderDocumentMessages.Delivery, shipment.DeliveryDate, shipment.StartsAt, shipment.EndsAt));
            section.AddParagraph(Text(OrderDocumentMessages.Status, localizer.GetMessage(OrderStatusNames.GetResourceKey(shipment.Status))));
            var table = section.AddTable();
            table.Borders.Width = 0.3;
            foreach (var width in new[] { 7.0, 2.0, 3.0, 3.4 })
                table.AddColumn(Unit.FromCentimeter(width));
            var header = table.AddRow();
            header.HeadingFormat = true;
            header.Shading.Color = Colors.LightGray;
            SetCells(header, Text(OrderDocumentMessages.ProductUnit), Text(OrderDocumentMessages.Quantity), Text(OrderDocumentMessages.UnitPrice), Text(OrderDocumentMessages.LineTotal));
            foreach (var item in shipment.Items)
            {
                SetCells(table.AddRow(), $"{item.ProductName} / {item.UnitName}",
                    item.Quantity.ToString("0.###", CultureInfo.InvariantCulture),
                    Money(item.UnitPrice, purchase.Totals.CurrencyCode),
                    Money(item.LineTotal, purchase.Totals.CurrencyCode));
            }
            section.AddParagraph(Text(OrderDocumentMessages.ShipmentAmounts, Money(shipment.Subtotal, purchase.Totals.CurrencyCode), Money(shipment.DeliveryFee, purchase.Totals.CurrencyCode)));
            if (shipment.DiscountAmount.HasValue)
                section.AddParagraph(Text(OrderDocumentMessages.ShipmentDiscount, Money(shipment.DiscountAmount.Value, purchase.Totals.CurrencyCode), Money(shipment.GrandTotal!.Value, purchase.Totals.CurrencyCode)));
            if (shipment.Tax is not null)
            {
                var tax = shipment.Tax;
                section.AddParagraph(Text(OrderDocumentMessages.TaxSeller, tax.Gstin ?? Text(OrderDocumentMessages.Unavailable),
                    tax.SellerStateName is null ? tax.SellerStateCode ?? Text(OrderDocumentMessages.Unavailable) : $"{tax.SellerStateName} ({tax.SellerStateCode})",
                    tax.SupplyStateName is null ? tax.SupplyStateCode ?? Text(OrderDocumentMessages.Unavailable) : $"{tax.SupplyStateName} ({tax.SupplyStateCode})"));
                foreach (var line in tax.Items.Append(tax.Delivery))
                {
                    if (!line.IsConfigured) continue;
                    section.AddParagraph(Text(OrderDocumentMessages.TaxLine, line.ProductName, line.HsnCode ?? "—", line.GstRate,
                        Money(line.TaxableAmount, purchase.Totals.CurrencyCode), Money(line.CgstAmount, purchase.Totals.CurrencyCode),
                        Money(line.SgstAmount, purchase.Totals.CurrencyCode), Money(line.UtgstAmount, purchase.Totals.CurrencyCode),
                        Money(line.IgstAmount, purchase.Totals.CurrencyCode), Money(line.TaxAmount, purchase.Totals.CurrencyCode)));
                }
            }
        }

        var totalsStart = section.Elements.Count;
        section.AddParagraph(Text(OrderDocumentMessages.Totals), StyleNames.Heading2);
        section.AddParagraph(Text(OrderDocumentMessages.Subtotal, Money(purchase.Totals.Subtotal, purchase.Totals.CurrencyCode)));
        section.AddParagraph(Text(OrderDocumentMessages.DeliveryFee, Money(purchase.Totals.DeliveryFee, purchase.Totals.CurrencyCode)));
        section.AddParagraph(Text(OrderDocumentMessages.Discount, Money(purchase.Totals.DiscountAmount, purchase.Totals.CurrencyCode), purchase.CouponCode));
        section.AddParagraph(Text(OrderDocumentMessages.GrandTotal, Money(purchase.Totals.GrandTotal, purchase.Totals.CurrencyCode)));
        if (purchase.Totals.RewardsRedeemed > 0)
            section.AddParagraph(Text(OrderDocumentMessages.Rewards, purchase.Totals.RewardsRedeemed, Money(Math.Min(purchase.Totals.RewardsRedeemed, purchase.Totals.DiscountAmount), purchase.Totals.CurrencyCode)));
        section.AddParagraph(Text(OrderDocumentMessages.PaymentAmounts, Money(purchase.AmountPaid, purchase.Totals.CurrencyCode), Money(purchase.AmountRefunded, purchase.Totals.CurrencyCode), Money(purchase.AmountDue, purchase.Totals.CurrencyCode)));
        if (purchase.Payment is not null)
        {
            section.AddParagraph(Text(OrderDocumentMessages.PaymentMethod, Text(purchase.Payment.Method == PaymentMethods.CashOnDelivery ? OrderDocumentMessages.CashOnDelivery : OrderDocumentMessages.Razorpay)));
            section.AddParagraph(Text(OrderDocumentMessages.PaymentStatus, localizer.GetMessage(OrderStatusNames.PaymentResourceKey(purchase.Payment.Status))));
            if (purchase.Payment.GatewayReference is not null)
                section.AddParagraph(Text(OrderDocumentMessages.PaymentReference, purchase.Payment.GatewayReference));
        }
        if (purchase.Tax is not null)
        {
            var tax = purchase.Tax;
            section.AddParagraph(Text(OrderDocumentMessages.TaxTotals,
                Money(tax.TaxableAmount, purchase.Totals.CurrencyCode), Money(tax.CgstAmount, purchase.Totals.CurrencyCode),
                Money(tax.SgstAmount, purchase.Totals.CurrencyCode), Money(tax.UtgstAmount, purchase.Totals.CurrencyCode),
                Money(tax.IgstAmount, purchase.Totals.CurrencyCode), Money(tax.TaxAmount, purchase.Totals.CurrencyCode)));
            section.AddParagraph(Text(OrderDocumentMessages.TaxIncluded));
            if (!tax.IsConfigured) section.AddParagraph(Text(OrderDocumentMessages.TaxIncomplete));
        }
        else section.AddParagraph(Text(OrderDocumentMessages.TaxNote));
        for (var index = totalsStart; index < section.Elements.Count - 1; index++)
        {
            if (section.Elements[index] is Paragraph paragraph) paragraph.Format.KeepWithNext = true;
        }
        var footer = section.Footers.Primary.AddParagraph();
        footer.Format.Alignment = ParagraphAlignment.Center;
        footer.AddText(Text(OrderDocumentMessages.Footer));
        footer.AddPageField();
        footer.AddText(Text(OrderDocumentMessages.FooterOf));
        footer.AddNumPagesField();
        var renderer = new PdfDocumentRenderer { Document = document };
        renderer.RenderDocument();
        using var output = new MemoryStream();
        renderer.PdfDocument.Save(output, false);
        return output.ToArray();
    }

    private static string Money(decimal amount, string currency)
    {
        return $"{currency} {amount.ToString("0.00", CultureInfo.InvariantCulture)}";
    }

    private static void SetCells(Row row, params string[] values)
    {
        for (var index = 0; index < values.Length; index++)
            row.Cells[index].AddParagraph(values[index]);
    }
}

