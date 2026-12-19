using PdfSharp.Fonts;

namespace FreshCart.Service.Orders;
internal sealed class OrderPdfFontResolver : IFontResolver
{
    private const string RegularFace = "NotoSans-Regular";
    private const string BoldFace = "NotoSans-Bold";

    public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic)
    {
        return new FontResolverInfo(bold ? BoldFace : RegularFace, false, italic);
    }

    public byte[] GetFont(string faceName)
    {
        var resource = faceName == BoldFace ? "FreshCart.Service.Orders.Fonts.NotoSans-Bold.ttf" : "FreshCart.Service.Orders.Fonts.NotoSans-Regular.ttf";
        using var stream = typeof(OrderPdfFontResolver).Assembly.GetManifestResourceStream(resource) ?? throw new InvalidOperationException("The invoice font resource is missing.");
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);

        return buffer.ToArray();
    }
}
