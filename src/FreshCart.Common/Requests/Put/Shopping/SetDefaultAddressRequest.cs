namespace FreshCart.Common.Requests.Put.Shopping;

/// <summary>Route values accepted by Addresses.SetDefault.</summary>
public sealed class SetDefaultAddressRequest
{
    public Guid AddressId { get; set; }
}
