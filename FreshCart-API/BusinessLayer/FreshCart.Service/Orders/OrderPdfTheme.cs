using MigraDoc.DocumentObjectModel;

namespace FreshCart.Service.Orders;
/// <summary>Colours, fonts and page measures shared by the invoice PDF builders.</summary>
internal static class OrderPdfTheme
{
    public const string FontName = "Noto Sans";
    public const double ContentWidthCentimeters = 17.8;
    public static readonly Color Brand = Color.FromRgb(15, 138, 84);
    public static readonly Color BrandDark = Color.FromRgb(10, 107, 64);
    public static readonly Color BrandSoft = Color.FromRgb(232, 245, 237);
    public static readonly Color Ink = Color.FromRgb(23, 38, 28);
    public static readonly Color Muted = Color.FromRgb(98, 112, 102);
    public static readonly Color Line = Color.FromRgb(214, 222, 215);
    public static readonly Color Zebra = Color.FromRgb(246, 249, 246);
    public static readonly Color Danger = Color.FromRgb(184, 40, 46);
    public static readonly Color DangerSoft = Color.FromRgb(253, 236, 236);
    public static readonly Color Amber = Color.FromRgb(166, 93, 8);
    public static readonly Color AmberSoft = Color.FromRgb(255, 244, 218);
}
