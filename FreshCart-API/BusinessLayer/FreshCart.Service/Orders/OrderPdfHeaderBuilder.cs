using FreshCart.Common.Constants;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;

namespace FreshCart.Service.Orders;
/// <summary>Builds the brand header, the invoice facts strip, the running page header and the status notices.</summary>
internal static class OrderPdfHeaderBuilder
{
    /// <summary>Adds the brand header, the facts strip and any cancellation, refund, revision or historical notices.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    public static void Add(Section section, OrderPdfContext context)
    {
        AddBrandHeader(section, context);
        AddFacts(section, context);
        AddNotices(section, context);
    }

    /// <summary>Adds the compact header printed from the second page on.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    public static void AddRunningHeader(Section section, OrderPdfContext context)
    {
        var table = OrderPdfBlocks.CreateTable(8.9, 8.9);
        table.Borders.Bottom.Width = 0.75;
        table.Borders.Bottom.Color = OrderPdfTheme.Brand;
        var row = table.AddRow();
        OrderPdfBlocks.Write(row.Cells[0], "FreshCart", 10, true, OrderPdfTheme.Brand);
        OrderPdfBlocks.Write(row.Cells[1], TitleText(context) + "  " + context.Purchase.DocumentNumber, 8, false, OrderPdfTheme.Muted, ParagraphAlignment.Right);
        section.Headers.Primary.Add(table);
    }

    /// <summary>Gets the document title: Tax invoice when a seller GSTIN was recorded, otherwise Invoice.</summary>
    /// <param name="context">The document context.</param>
    /// <returns>The title.</returns>
    public static string TitleText(OrderPdfContext context)
    {
        return context.Text(context.IsTaxInvoice ? OrderDocumentMessages.TitleTax : OrderDocumentMessages.Title);
    }

    /// <summary>Adds the logo, the brand name and the document title with the order status.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    private static void AddBrandHeader(Section section, OrderPdfContext context)
    {
        var table = OrderPdfBlocks.NewTable(section, 1.5, 6.3, 10.0);
        table.LeftPadding = 0;
        table.RightPadding = 0;
        var row = table.AddRow();
        row.VerticalAlignment = VerticalAlignment.Center;
        row.HeightRule = RowHeightRule.Exactly;
        row.Height = Unit.FromCentimeter(1.3);
        OrderPdfBlocks.Write(row.Cells[1], "FreshCart", 21, true, OrderPdfTheme.Brand);
        var title = OrderPdfBlocks.Write(row.Cells[2], TitleText(context).ToUpperInvariant(), 20, true, OrderPdfTheme.Ink, ParagraphAlignment.Right);
        title.Format.SpaceAfter = 1;
        if (context.Purchase.RevisionNumber > 0)
            OrderPdfBlocks.Write(row.Cells[2], context.Text(OrderDocumentMessages.TitleRevised, context.Purchase.RevisionNumber), 9, true, OrderPdfTheme.Amber, ParagraphAlignment.Right);

        var rule = section.AddParagraph();
        rule.Format.Borders.Bottom.Width = 1.5;
        rule.Format.Borders.Bottom.Color = OrderPdfTheme.Brand;
        rule.Format.Font.Size = 2;
        rule.Format.SpaceBefore = 3;
        rule.Format.SpaceAfter = 8;
    }

    /// <summary>Adds the shaded strip with the invoice number, order number, issue date, status and payment.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    private static void AddFacts(Section section, OrderPdfContext context)
    {
        var purchase = context.Purchase;
        var table = OrderPdfBlocks.NewTable(section, 7.4, 5.2, 5.2);
        table.TopPadding = 4;
        table.BottomPadding = 4;
        table.LeftPadding = 8;
        table.Shading.Color = OrderPdfTheme.BrandSoft;
        var first = table.AddRow();
        OrderPdfBlocks.LabelledValue(first.Cells[0], context.Text(OrderDocumentMessages.InvoiceNumber), purchase.DocumentNumber);
        OrderPdfBlocks.LabelledValue(first.Cells[1], context.Text(OrderDocumentMessages.OrderNumber), purchase.Totals.OrderNumber);
        OrderPdfBlocks.LabelledValue(first.Cells[2], context.Text(OrderDocumentMessages.IssueDate), OrderPdfContext.Date(purchase.IssuedAtUtc));
        var second = table.AddRow();
        var status = OrderPdfBlocks.LabelledValue(second.Cells[0], context.Text(OrderDocumentMessages.Status), context.OrderStatus(purchase.Totals.OrderStatus));
        status.Format.Font.Color = StatusColor(purchase.Totals.OrderStatus);
        if (purchase.Payment is not null)
        {
            var method = purchase.Payment.Method == PaymentMethods.CashOnDelivery ? OrderDocumentMessages.CashOnDelivery : OrderDocumentMessages.Razorpay;
            OrderPdfBlocks.LabelledValue(second.Cells[1], context.Text(OrderDocumentMessages.PaymentMethod), context.Text(method));
            OrderPdfBlocks.LabelledValue(second.Cells[2], context.Text(OrderDocumentMessages.PaymentStatus), context.PaymentStatus(purchase.Payment.Status));
        }

        OrderPdfBlocks.Space(section, 10);
    }

    /// <summary>Adds the cancelled, refunded, revised and historical-details notices.</summary>
    /// <param name="section">The section.</param>
    /// <param name="context">The document context.</param>
    private static void AddNotices(Section section, OrderPdfContext context)
    {
        var purchase = context.Purchase;
        if (purchase.RevisionNumber > 0)
        {
            var reason = string.IsNullOrWhiteSpace(purchase.RevisionReason) ? string.Empty : context.Text(OrderDocumentMessages.RevisionReason) + ": " + purchase.RevisionReason + ". ";
            OrderPdfBlocks.Notice(section, reason + context.Text(OrderDocumentMessages.RevisionNote), OrderPdfTheme.Amber, OrderPdfTheme.AmberSoft, context.Text(OrderDocumentMessages.TitleRevised, purchase.RevisionNumber));
        }

        if (purchase.Totals.OrderStatus == OrderStatuses.Cancelled)
            OrderPdfBlocks.Notice(section, context.Text(OrderDocumentMessages.CancelledNote), OrderPdfTheme.Danger, OrderPdfTheme.DangerSoft);

        if (purchase.AmountRefunded > 0)
            OrderPdfBlocks.Notice(section, context.Text(OrderDocumentMessages.RefundedNote, context.Money(purchase.AmountRefunded)), OrderPdfTheme.Brand, OrderPdfTheme.BrandSoft);

        if (!purchase.HistoricalDetailsAvailable)
            OrderPdfBlocks.Notice(section, context.Text(OrderDocumentMessages.Legacy), OrderPdfTheme.Muted, OrderPdfTheme.Zebra);
    }

    /// <summary>Picks the text colour of an order status.</summary>
    /// <param name="status">The order status code.</param>
    /// <returns>Green for delivered, red for cancelled and amber while in progress.</returns>
    private static Color StatusColor(byte status)
    {
        return status switch
        {
            OrderStatuses.Delivered => OrderPdfTheme.BrandDark,
            OrderStatuses.Cancelled => OrderPdfTheme.Danger,
            _ => OrderPdfTheme.Amber
        };
    }

}
