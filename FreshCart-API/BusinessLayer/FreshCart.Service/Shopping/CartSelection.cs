using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;
using FreshCart.Common.Validation;

namespace FreshCart.Service.Shopping;
internal static class CartSelection
{
    /// <summary>Narrows cart items to the explicitly selected product variants, or keeps all items when nothing is selected.</summary>
    /// <param name="items">Items currently in the cart.</param>
    /// <param name="selectedIds">Selected product variant ids, or null to keep every item.</param>
    /// <returns>The selected cart items.</returns>
    internal static IReadOnlyList<Entities.Shopping.CartItem> Apply(IReadOnlyList<Entities.Shopping.CartItem> items, IReadOnlyList<Guid>? selectedIds)
    {
        if (selectedIds is null)
        {
            return items;
        }

        Guard.ThrowIf<ValidationAppException>(selectedIds.Count == 0 || selectedIds.Count > CartPolicy.MaximumSelectedProducts || selectedIds.Contains(Guid.Empty) || selectedIds.Distinct().Count() != selectedIds.Count, AppErrorCodes.Validation);

        var selected = selectedIds.ToHashSet();
        var result = items.Where(item => selected.Contains(item.ProductVariantId)).ToArray();
        Guard.ThrowIf<ConflictAppException>(result.Length != selected.Count, AppErrorCodes.CheckoutCartChanged);

        return result;
    }
}
