namespace FreshCart.Common.Support;

public sealed class SupportStatusRequest
{
    [System.ComponentModel.DataAnnotations.Range(0, 1)]
    public byte Status { get; set; }
}
