using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;

namespace FreshCart.Common.Validation;
/// <summary>Resolves the sort key and direction of a paged list against the keys the list allows.</summary>
public static class SortPolicy
{
    /// <summary>Checks the requested sort and direction and applies the list defaults.</summary>
    /// <param name="sort">The requested sort key, or empty for the default.</param>
    /// <param name="direction">The requested direction (<c>asc</c> or <c>desc</c>), or empty for the default.</param>
    /// <param name="allowedSorts">The sort keys the list allows.</param>
    /// <param name="defaultSort">The key used when none is requested; it must be in the allowed keys.</param>
    /// <param name="defaultDescending">The direction used when neither a sort nor a direction is requested; a requested sort without a direction is ascending.</param>
    /// <returns>The canonical sort key and whether it sorts descending.</returns>
    /// <exception cref="ValidationAppException">The sort key or the direction is not allowed.</exception>
    public static (string SortBy, bool SortDescending) Resolve(string? sort, string? direction, IReadOnlyCollection<string> allowedSorts, string defaultSort, bool defaultDescending)
    {
        var sortBy = defaultSort;
        var sortDescending = defaultDescending;
        if (!string.IsNullOrWhiteSpace(sort))
        {
            sortBy = allowedSorts.FirstOrDefault(key => string.Equals(key, sort.Trim(), StringComparison.OrdinalIgnoreCase)) ?? string.Empty;
            Guard.ThrowIf<ValidationAppException>(sortBy.Length == 0, AppErrorCodes.InvalidSort);

            sortDescending = false;
        }

        if (!string.IsNullOrWhiteSpace(direction))
        {
            var isAscending = string.Equals(direction.Trim(), SortDirections.Ascending, StringComparison.OrdinalIgnoreCase);
            var isDescending = string.Equals(direction.Trim(), SortDirections.Descending, StringComparison.OrdinalIgnoreCase);
            Guard.ThrowIfNot<ValidationAppException>(isAscending || isDescending, AppErrorCodes.InvalidSortDirection);

            sortDescending = isDescending;
        }

        return (sortBy, sortDescending);
    }
}
