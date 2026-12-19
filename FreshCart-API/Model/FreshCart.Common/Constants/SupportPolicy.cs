namespace FreshCart.Common.Constants;
public static class SupportPolicy
{
    public const byte Open = 0;
    public const byte Closed = 1;
    public const int MaximumFileBytes = 5 * 1024 * 1024;
    public const int MaximumRequestBytes = (MaximumFileBytes + 2) / 3 * 4 + FileTransferPolicy.EnvelopeBytes;
    public const int MaximumCaseBytes = 25 * 1024 * 1024;
    public const int MaximumAttachments = 10;
    public const string Customer = "Customer";
    public const string ShopTeam = "Shop team";
    public const string PlatformTeam = "Platform support";
    public const string InvalidAttachment = "support_attachment_invalid";
    public const string CaseClosed = "support_case_closed";
}
