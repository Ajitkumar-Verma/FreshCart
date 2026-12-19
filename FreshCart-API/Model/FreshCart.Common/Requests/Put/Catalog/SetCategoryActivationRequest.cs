namespace FreshCart.Common.Requests.Put.Catalog;

/// <summary>Dedicated input contract for CategoryActivationRequest.</summary>
public sealed class SetCategoryActivationRequest
{
    public bool IsActive { get; set; }
}
