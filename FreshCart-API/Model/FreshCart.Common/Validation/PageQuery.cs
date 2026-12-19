using FreshCart.Common.Constants;
using FreshCart.Common.Contracts;
using FreshCart.Common.Exceptions;

namespace FreshCart.Common.Validation;
/// <summary>Shared paging rules for the services of paged lists.</summary>
public static class PageQuery
{
    /// <summary>Checks the page, page size and query length and trims the query in place.</summary>
    /// <param name="request">The page request.</param>
    /// <exception cref="ValidationAppException">The page, page size or query is outside the paging policy.</exception>
    public static void Validate(PageRequest request)
    {
        Guard.ThrowIf<ValidationAppException>(request.Page is < 1 or > PagingPolicy.MaximumPage || request.PageSize is < 1 or > PagingPolicy.MaximumSize || request.Query?.Length > PagingPolicy.MaximumQueryLength, AppErrorCodes.Validation);

        request.Query = request.Query?.Trim();
    }

    /// <summary>Gets the number of rows before the requested page.</summary>
    /// <param name="request">The validated page request.</param>
    /// <returns>The offset for <c>OFFSET ... ROWS</c>.</returns>
    public static int Skip(PageRequest request)
    {
        return (request.Page - 1) * request.PageSize;
    }
}
