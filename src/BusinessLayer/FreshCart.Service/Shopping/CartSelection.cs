using Entities = FreshCart.Common.Entities;
using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;

namespace FreshCart.Service.Shopping;
internal static class CartSelection
{
    internal static IReadOnlyList<Entities.Shopping.CartItem> Apply(IReadOnlyList<Entities.Shopping.CartItem> items, IReadOnlyList<Guid>? selectedIds)
    {
        if (selectedIds is null)
            return items;
        if (selectedIds.Count == 0 || selectedIds.Count > CartPolicy.MaximumSelectedProducts || selectedIds.Contains(Guid.Empty) || selectedIds.Distinct().Count() != selectedIds.Count)
            throw new ValidationAppException();
        var selected = selectedIds.ToHashSet();
        var result = items.Where(item => selected.Contains(item.ProductVariantId)).ToArray();
        if (result.Length != selected.Count)
            throw new ConflictAppException(AppErrorCodes.CheckoutCartChanged);

        return result;
    }
}
