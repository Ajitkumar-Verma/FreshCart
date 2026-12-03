using FreshCart.Common.Constants;
using FreshCart.Common.Exceptions;

namespace FreshCart.Common.Validation;

public static class LookupQuery
{
    public static string Normalize(string? query)
    {
        var value = query?.Trim() ?? string.Empty;
        if (value.Length > LookupPolicy.MaximumQueryLength ||
            value.Length > 0 && value.Length < LookupPolicy.MinimumQueryLength)
            throw new ValidationAppException();
        return value;
    }
}
