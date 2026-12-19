namespace FreshCart.Common.Entities.Orders;
public sealed class OrderRecipient
{
    public Guid UserId { get; set; }

    public Guid? AddressId { get; set; }

    public string DisplayName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}
