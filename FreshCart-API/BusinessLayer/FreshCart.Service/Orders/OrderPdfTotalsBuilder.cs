using FreshCart.Common.Constants;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;

namespace FreshCart.Service.Orders;
/// <summary>Builds the payment details beside the order summary, the amount in words and the tax notes.</summary>
internal static class OrderPdfTotalsBuilder
{
    /// <summary>Adds the payment details, the order summary with the grand total, the amount in words and the tax notes.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    public static void Add(Section section, OrderPdfContext context)
    {
        var left = BuildPaymentRows(context);
        var right = BuildSummaryRows(context);
        var table = OrderPdfBlocks.NewTable(section, 3.3, 4.9, 0.6, 5.2, 3.8);
        table.LeftPadding = 5;
        table.RightPadding = 5;
        var heading = table.AddRow();
        heading.KeepWith = Math.Max(left.Count, right.Count);
        AddHeading(heading.Cells[0], context.Text(OrderDocumentMessages.PaymentDetails), 1);
        AddHeading(heading.Cells[3], context.Text(OrderDocumentMessages.Summary), 1);
        for (var index = 0; index < Math.Max(left.Count, right.Count); index++)
        {
            var row = table.AddRow();
            row.KeepWith = Math.Max(left.Count, right.Count) - index - 1;
            if (index < left.Count)
            {
                OrderPdfBlocks.Write(row.Cells[0], left[index].Label, 8.5, false, OrderPdfTheme.Muted);
                OrderPdfBlocks.Write(row.Cells[1], left[index].Value, 8.5, left[index].Strong, left[index].Color, ParagraphAlignment.Right);
            }

            if (index < right.Count)
                WriteSummaryCells(row, right[index]);
        }

        OrderPdfBlocks.Space(section, 6);
        AddWords(section, context);
        AddNotes(section, context);
    }

    /// <summary>Builds the left-hand payment rows.</summary>
    /// <param name="context">The document context.</param>
    /// <returns>The label, value and emphasis of each row.</returns>
    private static List<(string Label, string Value, bool Strong, Color? Color)> BuildPaymentRows(OrderPdfContext context)
    {
        var purchase = context.Purchase;
        var rows = new List<(string Label, string Value, bool Strong, Color? Color)>();
        if (purchase.Payment is not null)
        {
            rows.Add((context.Text(OrderDocumentMessages.PaymentMethod), context.Text(purchase.Payment.Method == PaymentMethods.CashOnDelivery ? OrderDocumentMessages.CashOnDelivery : OrderDocumentMessages.Razorpay), false, null));
            rows.Add((context.Text(OrderDocumentMessages.PaymentStatus), context.PaymentStatus(purchase.Payment.Status), false, null));
            if (!string.IsNullOrWhiteSpace(purchase.Payment.GatewayReference))
                rows.Add((context.Text(OrderDocumentMessages.PaymentReference), purchase.Payment.GatewayReference, false, null));
        }

        rows.Add((context.Text(OrderDocumentMessages.AmountPaid), context.Money(purchase.AmountPaid), false, null));
        if (purchase.AmountRefunded > 0)
            rows.Add((context.Text(OrderDocumentMessages.AmountRefunded), context.Money(purchase.AmountRefunded), false, null));

        var credit = Math.Max(0, purchase.AmountPaid - purchase.AmountRefunded - purchase.Totals.GrandTotal);
        if (credit > 0)
            rows.Add((context.Text(OrderDocumentMessages.CreditBalance), context.Money(credit), true, OrderPdfTheme.BrandDark));
        else
            rows.Add((context.Text(OrderDocumentMessages.AmountDue), context.Money(purchase.AmountDue), true, purchase.AmountDue > 0 ? OrderPdfTheme.Amber : null));

        return rows;
    }

    /// <summary>Builds the right-hand order summary rows.</summary>
    /// <param name="context">The document context.</param>
    /// <returns>The label, value and kind of each row; kind 2 is the grand total and kind 1 an informational row.</returns>
    private static List<(string Label, string Value, int Kind)> BuildSummaryRows(OrderPdfContext context)
    {
        var purchase = context.Purchase;
        var totals = purchase.Totals;
        var rows = new List<(string Label, string Value, int Kind)>
        {
            (context.Text(OrderDocumentMessages.Subtotal), context.Money(totals.Subtotal), 0),
            (context.Text(OrderDocumentMessages.DeliveryFee), context.Money(totals.DeliveryFee), 0)
        };
        var rewardValue = totals.RewardsRedeemed > 0 ? Math.Min(totals.RewardsRedeemed, totals.DiscountAmount) : 0;
        var couponValue = totals.DiscountAmount - rewardValue;
        if (couponValue > 0)
        {
            var label = string.IsNullOrWhiteSpace(purchase.CouponCode) ? context.Text(OrderDocumentMessages.Discount) : context.Text(OrderDocumentMessages.DiscountCoupon, purchase.CouponCode);
            rows.Add((label, "-" + context.Money(couponValue), 0));
        }

        if (rewardValue > 0)
            rows.Add((context.Text(OrderDocumentMessages.Rewards, totals.RewardsRedeemed), "-" + context.Money(rewardValue), 0));

        rows.Add((context.Text(OrderDocumentMessages.GrandTotal), context.Money(totals.GrandTotal), 2));
        if (purchase.Tax is not null && purchase.Tax.TaxAmount > 0)
            rows.Add((context.Text(OrderDocumentMessages.GstIncluded), context.Money(purchase.Tax.TaxAmount), 1));

        return rows;
    }

    /// <summary>Writes a summary row into the last two cells of a table row.</summary>
    /// <param name="row">The table row.</param>
    /// <param name="summary">The label, value and kind of the row.</param>
    private static void WriteSummaryCells(Row row, (string Label, string Value, int Kind) summary)
    {
        var grand = summary.Kind == 2;
        if (grand)
        {
            row.Cells[3].MergeRight = 1;
            row.Cells[3].Shading.Color = OrderPdfTheme.Brand;
            var paragraph = row.Cells[3].AddParagraph();
            OrderPdfBlocks.Style(paragraph, 10.5, true, Colors.White, ParagraphAlignment.Left);
            paragraph.Format.TabStops.AddTabStop(Unit.FromCentimeter(8.55), TabAlignment.Right);
            paragraph.Format.SpaceBefore = 2;
            paragraph.Format.SpaceAfter = 2;
            paragraph.AddText(summary.Label + "\t" + summary.Value);

            return;
        }

        var info = summary.Kind == 1;
        OrderPdfBlocks.Write(row.Cells[3], summary.Label, 8.5, false, OrderPdfTheme.Muted);
        OrderPdfBlocks.Write(row.Cells[4], summary.Value, 8.5, false, info ? OrderPdfTheme.Muted : OrderPdfTheme.Ink, ParagraphAlignment.Right);
    }

    /// <summary>Adds a small green caption with a rule under it, spanning the given number of cells.</summary>
    /// <param name="cell">The first cell of the caption.</param>
    /// <param name="caption">The caption.</param>
    /// <param name="mergeRight">How many following cells the caption spans.</param>
    private static void AddHeading(Cell cell, string caption, int mergeRight)
    {
        cell.MergeRight = mergeRight;
        var paragraph = OrderPdfBlocks.Write(cell, caption.ToUpperInvariant(), 7.5, true, OrderPdfTheme.Brand);
        paragraph.Format.Borders.Bottom.Width = 0.75;
        paragraph.Format.Borders.Bottom.Color = OrderPdfTheme.Line;
        paragraph.Format.SpaceAfter = 2;
    }

    /// <summary>Adds the grand total in words for rupee invoices.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    private static void AddWords(Section section, OrderPdfContext context)
    {
        var words = context.IsRupee ? OrderPdfFormat.RupeesInWords(context.Purchase.Totals.GrandTotal) : null;
        if (words is null)
            return;

        var table = OrderPdfBlocks.NewTable(section, OrderPdfTheme.ContentWidthCentimeters);
        table.LeftPadding = 8;
        table.TopPadding = 4;
        table.BottomPadding = 4;
        var row = table.AddRow();
        row.Shading.Color = OrderPdfTheme.BrandSoft;
        var paragraph = row.Cells[0].AddParagraph();
        OrderPdfBlocks.Style(paragraph, 8.5, true, OrderPdfTheme.BrandDark, ParagraphAlignment.Left);
        var label = paragraph.AddFormattedText(context.Text(OrderDocumentMessages.AmountWords) + ":  ");
        label.Bold = false;
        label.Color = OrderPdfTheme.Muted;
        paragraph.AddText(words);
        OrderPdfBlocks.Space(section, 6);
    }

    /// <summary>Adds the GST-inclusive note, or the note that tax details were not recorded.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    private static void AddNotes(Section section, OrderPdfContext context)
    {
        var tax = context.Purchase.Tax;
        var note = section.AddParagraph(context.Text(tax is null ? OrderDocumentMessages.TaxNote : OrderDocumentMessages.TaxIncluded));
        OrderPdfBlocks.Style(note, 7.5, false, OrderPdfTheme.Muted, ParagraphAlignment.Left);
        if (tax is not null && !tax.IsConfigured && context.Purchase.Shipments.All(shipment => shipment.Tax is null))
        {
            var incomplete = section.AddParagraph(context.Text(OrderDocumentMessages.TaxIncomplete));
            OrderPdfBlocks.Style(incomplete, 7.5, false, OrderPdfTheme.Amber, ParagraphAlignment.Left);
        }
    }
}
