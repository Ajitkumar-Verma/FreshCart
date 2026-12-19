using FreshCart.Common.Validation;

namespace FreshCart.Common.Contracts;
/// <summary>The checked paging, search and sort values every paged list passes to its stored procedure.</summary>
public sealed class PageArguments
{
    /// <summary>Initializes a new instance of the <see cref="PageArguments"/> class.</summary>
    /// <param name="page">The page number, from 1.</param>
    /// <param name="pageSize">The number of rows per page.</param>
    /// <param name="skip">The number of rows before the page (<c>OFFSET</c>).</param>
    /// <param name="query">The trimmed search text, empty when there is none.</param>
    /// <param name="sortBy">The canonical sort key.</param>
    /// <param name="sortDescending">Whether the order is descending.</param>
    public PageArguments(int page, int pageSize, int skip, string query, string sortBy, bool sortDescending)
    {
        Page = page;
        PageSize = pageSize;
        Skip = skip;
        Query = query;
        SortBy = sortBy;
        SortDescending = sortDescending;
    }

    /// <summary>Gets or sets the page number, from 1.</summary>
    public int Page { get; set; }

    /// <summary>Gets or sets the number of rows per page.</summary>
    public int PageSize { get; set; }

    /// <summary>Gets or sets the number of rows before the page.</summary>
    public int Skip { get; set; }

    /// <summary>Gets or sets the trimmed search text, empty when there is none.</summary>
    public string Query { get; set; }

    /// <summary>Gets or sets the canonical sort key.</summary>
    public string SortBy { get; set; }

    /// <summary>Gets or sets a value indicating whether the order is descending.</summary>
    public bool SortDescending { get; set; }

    /// <summary>Validates the request against the paging policy and resolves its sort against the list's <see cref="SortSpec"/>.</summary>
    /// <param name="request">The page request (a derived class may add the list's own filters).</param>
    /// <param name="sort">The list's allowed sort keys and defaults.</param>
    /// <returns>The values for the stored procedure.</returns>
    /// <exception cref="Exceptions.ValidationAppException">The page, page size, query, sort key or direction is not allowed.</exception>
    public static PageArguments From(SortablePageRequest request, SortSpec sort)
    {
        PageQuery.Validate(request);
        var (sortBy, sortDescending) = SortPolicy.Resolve(request.Sort, request.Direction, sort.Allowed, sort.Default, sort.DefaultDescending);

        return new PageArguments(request.Page, request.PageSize, PageQuery.Skip(request), request.Query ?? string.Empty, sortBy, sortDescending);
    }
}
