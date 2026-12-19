namespace FreshCart.Common.Contracts;
public sealed class PageResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();

    public int Page { get; set; }

    public int PageSize { get; set; }

    public bool HasMore { get; set; }

    /// <summary>Rows matching the search over all pages. 0 on the older paged endpoints that do not count; use <see cref="HasMore"/> there.</summary>
    public int TotalCount { get; set; }

    /// <summary>Converts each row of the page and keeps the paging values.</summary>
    /// <typeparam name="TResult">The converted row type.</typeparam>
    /// <param name="convert">Converts one row.</param>
    /// <returns>The same page holding the converted rows.</returns>
    public PageResult<TResult> Map<TResult>(Func<T, TResult> convert)
    {
        return new PageResult<TResult>
        {
            Items = Items.Select(convert).ToArray(),
            Page = Page,
            PageSize = PageSize,
            HasMore = HasMore,
            TotalCount = TotalCount
        };
    }
}
