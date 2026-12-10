namespace FreshCart.Common.Requests.Put.Support;

/// <summary>Dedicated input contract for SupportStatusRequest.</summary>
public sealed class SetStatusSupportStatusRequest
{
    [System.ComponentModel.DataAnnotations.Range(0, 1)]
    public byte Status { get; set; }
}
