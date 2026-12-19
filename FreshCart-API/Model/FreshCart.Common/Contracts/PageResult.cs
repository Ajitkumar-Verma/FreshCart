namespace FreshCart.Common.Contracts;
public sealed class PageResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();

    public int Page { get; set; }

    public int PageSize { get; set; }

    public bool HasMore { get; set; }
}
