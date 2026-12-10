namespace FreshCart.Common.Dto.Orders;
public sealed class OrderPdf
{
    public string FileName { get; set; } = string.Empty;

    public byte[] Content { get; set; } = Array.Empty<byte>();
}
