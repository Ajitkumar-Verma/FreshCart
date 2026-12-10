namespace FreshCart.Common.Responses.Get.Shopping;

/// <summary>Dedicated response contract for Address.</summary>
public sealed class AddressResponse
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
