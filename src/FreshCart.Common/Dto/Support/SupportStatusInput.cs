namespace FreshCart.Common.Dto.Support;
public sealed class SupportStatusInput
{
    [System.ComponentModel.DataAnnotations.Range(0, 1)]
    public byte Status { get; set; }
}
