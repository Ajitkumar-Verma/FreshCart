using PdfSharp.Fonts;

namespace FreshCart.Service.Orders;

internal sealed class OrderPdfFontResolver : IFontResolver
{
    public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic)
    {
        return new FontResolverInfo("NotoSans", bold, italic);
    }

    public byte[] GetFont(string faceName)
    {
        using var stream = typeof(OrderPdfFontResolver).Assembly.GetManifestResourceStream(
            "FreshCart.Service.Orders.Fonts.NotoSans-Regular.ttf")
            ?? throw new InvalidOperationException("The invoice font resource is missing.");
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return buffer.ToArray();
    }
}

