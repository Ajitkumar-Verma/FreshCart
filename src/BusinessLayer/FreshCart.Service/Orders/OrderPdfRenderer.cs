using FreshCart.Common.Constants;
using FreshCart.Common.Orders;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;
using System.Globalization;

namespace FreshCart.Service.Orders;

internal static class OrderPdfRenderer
{
    private static readonly object FontLock = new();

    public static byte[] Render(OrderDocument purchase)
    {
        lock (FontLock)
        {
            GlobalFontSettings.FontResolver ??= new OrderPdfFontResolver();
        }

        var document = new Document();
        document.Info.Title = $"FreshCart purchase invoice {purchase.Totals.OrderNumber}";
        var normal = document.Styles[StyleNames.Normal]!;
        normal.Font.Name = "Noto Sans";
        normal.Font.Size = 10;
        normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(6);
        var section = document.AddSection();
        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.LeftMargin = Unit.FromCentimeter(1.8);
        section.PageSetup.RightMargin = Unit.FromCentimeter(1.8);
        section.AddParagraph("FreshCart purchase invoice", StyleNames.Heading1);
        section.AddParagraph($"Order {purchase.Totals.OrderNumber}");
        section.AddParagraph($"Document {purchase.DocumentNumber}");
        section.AddParagraph($"Issued {purchase.IssuedAtUtc:yyyy-MM-dd HH:mm} UTC");
        if (purchase.HistoricalDetailsAvailable)
        {
            section.AddParagraph($"Purchaser: {purchase.CustomerName} | {purchase.CustomerEmail}");
            var address = purchase.DeliveryAddress!;
            section.AddParagraph($"Deliver to: {address.RecipientName} | {address.Phone}");
            section.AddParagraph($"{address.AddressLine}, {address.City} {address.PostalCode}");
        }
        else
        {
            section.AddParagraph("Historical purchaser, seller and delivery details are unavailable for this older order.");
        }

        foreach (var shipment in purchase.Shipments)
        {
            section.AddParagraph(shipment.ShopName ?? $"Shop {shipment.ShopId}", StyleNames.Heading2);
            section.AddParagraph($"Dispatch branch: {shipment.BranchName ?? "Unavailable"}");
            if (shipment.DispatchAddress is not null)
                section.AddParagraph(shipment.DispatchAddress);
            section.AddParagraph($"Delivery: {shipment.DeliveryDate:yyyy-MM-dd} {shipment.StartsAt} - {shipment.EndsAt}");
            section.AddParagraph($"Status: {OrderStatusNames.Get(shipment.Status)}");
            var table = section.AddTable();
            table.Borders.Width = 0.3;
            foreach (var width in new[] { 7.0, 2.0, 3.0, 3.4 })
                table.AddColumn(Unit.FromCentimeter(width));
            var header = table.AddRow();
            header.HeadingFormat = true;
            header.Shading.Color = Colors.LightGray;
            SetCells(header, "Product / unit", "Quantity", "Unit price", "Line total");
            foreach (var item in shipment.Items)
            {
                SetCells(table.AddRow(), $"{item.ProductName} / {item.UnitName}",
                    item.Quantity.ToString("0.###", CultureInfo.InvariantCulture),
                    Money(item.UnitPrice, purchase.Totals.CurrencyCode),
                    Money(item.LineTotal, purchase.Totals.CurrencyCode));
            }
            section.AddParagraph($"Items {Money(shipment.Subtotal, purchase.Totals.CurrencyCode)} | Delivery {Money(shipment.DeliveryFee, purchase.Totals.CurrencyCode)}");
            if (shipment.DiscountAmount.HasValue)
                section.AddParagraph($"Discount {Money(shipment.DiscountAmount.Value, purchase.Totals.CurrencyCode)} | Shop total {Money(shipment.GrandTotal!.Value, purchase.Totals.CurrencyCode)}");
        }

        section.AddParagraph("Order totals", StyleNames.Heading2);
        section.AddParagraph($"Subtotal: {Money(purchase.Totals.Subtotal, purchase.Totals.CurrencyCode)}");
        section.AddParagraph($"Delivery: {Money(purchase.Totals.DeliveryFee, purchase.Totals.CurrencyCode)}");
        section.AddParagraph($"Discount: {Money(purchase.Totals.DiscountAmount, purchase.Totals.CurrencyCode)} {purchase.CouponCode}");
        section.AddParagraph($"Grand total: {Money(purchase.Totals.GrandTotal, purchase.Totals.CurrencyCode)}");
        section.AddParagraph($"Paid: {Money(purchase.AmountPaid, purchase.Totals.CurrencyCode)} | Refunded: {Money(purchase.AmountRefunded, purchase.Totals.CurrencyCode)} | Due: {Money(purchase.AmountDue, purchase.Totals.CurrencyCode)}");
        if (purchase.Payment is not null)
        {
            section.AddParagraph($"Payment method: {(purchase.Payment.Method == PaymentMethods.CashOnDelivery ? "Cash on delivery" : "Razorpay")}");
            section.AddParagraph($"Payment status: {OrderStatusNames.Payment(purchase.Payment.Status)}");
            if (purchase.Payment.GatewayReference is not null)
                section.AddParagraph($"Payment reference: {purchase.Payment.GatewayReference}");
        }
        section.AddParagraph("Amounts reflect the recorded purchase. Tax details are not configured.");
        var footer = section.Footers.Primary.AddParagraph();
        footer.Format.Alignment = ParagraphAlignment.Center;
        footer.AddText("FreshCart | Page ");
        footer.AddPageField();
        footer.AddText(" of ");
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

