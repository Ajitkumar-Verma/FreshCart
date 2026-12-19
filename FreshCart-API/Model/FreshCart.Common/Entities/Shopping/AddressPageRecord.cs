using FreshCart.Common.Entities.Paging;

namespace FreshCart.Common.Entities.Shopping;
public sealed class AddressPageRecord : PagedRecord
{
    public Guid Id { get; set; }

    public string Label { get; set; } = string.Empty;

    public string RecipientName { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public string AddressLine { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string PostalCode { get; set; } = string.Empty;

    public string? StateCode { get; set; }

    public string? DeliveryInstructions { get; set; }

    public bool IsDefault { get; set; }
}
