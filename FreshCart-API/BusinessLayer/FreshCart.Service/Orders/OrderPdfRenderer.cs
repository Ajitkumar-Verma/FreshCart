using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Localization;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace FreshCart.Service.Orders;
/// <summary>Renders a stored order document as an A4 GST invoice PDF. Amounts come from the stored snapshot and are never recomputed.</summary>
internal static class OrderPdfRenderer
{
    private static readonly object FontLock = new();

    /// <summary>Renders the invoice.</summary>
    /// <param name="purchase">The stored order document, including its revision and the live status and payment totals.</param>
    /// <param name="localizer">The catalog the labels come from.</param>
    /// <param name="generatedAtUtc">The time the PDF is generated, printed in the footer.</param>
    /// <returns>The PDF bytes.</returns>
    public static byte[] Render(Entities.Orders.OrderDocument purchase, IErrorLocalizer localizer, DateTime generatedAtUtc)
    {
        lock (FontLock)
        {
            GlobalFontSettings.FontResolver ??= new OrderPdfFontResolver();
        }

        var context = new OrderPdfContext(purchase, localizer, generatedAtUtc);
        var document = new Document();
        document.Info.Title = OrderPdfHeaderBuilder.TitleText(context) + " " + purchase.DocumentNumber;
        document.Info.Author = "FreshCart";
        var normal = document.Styles[StyleNames.Normal]!;
        normal.Font.Name = OrderPdfTheme.FontName;
        normal.Font.Size = 9;
        normal.Font.Color = OrderPdfTheme.Ink;
        normal.ParagraphFormat.SpaceAfter = 0;
        var section = document.AddSection();
        ConfigurePage(section);
        OrderPdfHeaderBuilder.AddRunningHeader(section, context);
        OrderPdfFooterBuilder.Add(section, context);
        OrderPdfHeaderBuilder.Add(section, context);
        OrderPdfPartiesBuilder.Add(section, context);
        var number = 0;
        foreach (var shipment in purchase.Shipments)
            OrderPdfShipmentBuilder.Add(section, context, shipment, ++number);

        OrderPdfTotalsBuilder.Add(section, context);
        AlignTables(section);
        var renderer = new PdfDocumentRenderer
        {
            Document = document
        };
        renderer.RenderDocument();
        OrderPdfLogo.Draw(renderer.PdfDocument.Pages[0], Unit.FromMillimeter(16).Point, Unit.FromMillimeter(20).Point + 1.9);
        using var output = new MemoryStream();
        renderer.PdfDocument.Save(output, false);

        return output.ToArray();
    }

    /// <summary>Pins every table to the left margin so its edge, not its text, lines up with the page margin.</summary>
    /// <param name="section">The section.</param>
    private static void AlignTables(Section section)
    {
        foreach (var element in section.Elements)
        {
            if (element is Table table)
                table.Rows.LeftIndent = Unit.Zero;
        }

        foreach (var footer in new[] { section.Footers.FirstPage, section.Footers.Primary })
        {
            foreach (var element in footer.Elements)
            {
                if (element is Table table)
                    table.Rows.LeftIndent = Unit.Zero;
            }
        }
    }

    /// <summary>Sets A4 with 16 mm margins and a header that appears only after the first page.</summary>
    /// <param name="section">The section.</param>
    private static void ConfigurePage(Section section)
    {
        var setup = section.PageSetup;
        setup.PageFormat = PageFormat.A4;
        setup.Orientation = Orientation.Portrait;
        setup.LeftMargin = Unit.FromMillimeter(16);
        setup.RightMargin = Unit.FromMillimeter(16);
        setup.TopMargin = Unit.FromMillimeter(20);
        setup.BottomMargin = Unit.FromMillimeter(22);
        setup.HeaderDistance = Unit.FromMillimeter(8);
        setup.FooterDistance = Unit.FromMillimeter(8);
        setup.DifferentFirstPageHeaderFooter = true;
    }
}
