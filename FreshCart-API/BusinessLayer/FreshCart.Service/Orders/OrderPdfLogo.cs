using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace FreshCart.Service.Orders;
/// <summary>Draws the FreshCart mark (a white leaf on a green rounded square) as vector shapes on the first page.</summary>
internal static class OrderPdfLogo
{
    private const double Size = 33;
    private const double Grid = 24;

    /// <summary>Draws the mark in the top-left corner of the content area.</summary>
    /// <param name="page">The first PDF page.</param>
    /// <param name="leftPoints">Distance of the mark from the left page edge in points.</param>
    /// <param name="topPoints">Distance of the mark from the top page edge in points.</param>
    public static void Draw(PdfPage page, double leftPoints, double topPoints)
    {
        using var graphics = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);
        graphics.DrawRoundedRectangle(new XSolidBrush(XColor.FromArgb(15, 138, 84)), leftPoints, topPoints, Size, Size, 9, 9);
        var scale = Size / Grid;
        var pen = new XPen(XColors.White, 2 * 0.65 * scale)
        {
            LineCap = XLineCap.Round,
            LineJoin = XLineJoin.Round
        };
        var outline = new XGraphicsPath();
        outline.AddBezier(Point(20, 4, leftPoints, topPoints), Point(11, 4, leftPoints, topPoints), Point(5, 8, leftPoints, topPoints), Point(5, 15, leftPoints, topPoints));
        outline.AddBezier(Point(5, 15, leftPoints, topPoints), Point(5, 17.76, leftPoints, topPoints), Point(7.24, 20, leftPoints, topPoints), Point(10, 20, leftPoints, topPoints));
        outline.AddBezier(Point(10, 20, leftPoints, topPoints), Point(17, 20, leftPoints, topPoints), Point(21, 13, leftPoints, topPoints), Point(20, 4, leftPoints, topPoints));
        graphics.DrawPath(pen, outline);
        var vein = new XGraphicsPath();
        vein.AddBezier(Point(4, 21, leftPoints, topPoints), Point(7, 15, leftPoints, topPoints), Point(11, 12, leftPoints, topPoints), Point(16, 9, leftPoints, topPoints));
        graphics.DrawPath(pen, vein);
    }

    /// <summary>Maps a point of the 24 by 24 icon grid (inset like the web logo) to page coordinates.</summary>
    /// <param name="x">Horizontal grid position.</param>
    /// <param name="y">Vertical grid position.</param>
    /// <param name="left">Left offset of the mark on the page.</param>
    /// <param name="top">Top offset of the mark on the page.</param>
    /// <returns>The page point.</returns>
    private static XPoint Point(double x, double y, double left, double top)
    {
        var scale = Size / Grid;

        return new XPoint(left + (4.2 + 0.65 * x) * scale, top + (4.2 + 0.65 * y) * scale);
    }
}
