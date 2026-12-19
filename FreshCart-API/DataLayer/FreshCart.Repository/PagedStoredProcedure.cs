using Dapper;
using FreshCart.Common.Contracts;
using FreshCart.Common.Entities.Paging;
using FreshCart.Common.Persistence;
using System.Data;

namespace FreshCart.Repository;

/// <summary>Reads one page from a paged list procedure (<c>@Query</c>, <c>@Skip</c>, <c>@Take</c>, <c>@SortBy</c>, <c>@SortDescending</c> plus the list's own filters).</summary>
public static class PagedStoredProcedure
{
    /// <summary>Runs the procedure on the unit of work's connection and transaction and builds the page from the rows' <c>TotalCount</c>.</summary>
    /// <typeparam name="T">The row type; it carries <c>TotalCount</c>.</typeparam>
    /// <param name="unitOfWork">Connection and transaction owner.</param>
    /// <param name="procedure">Name from the central <c>StoredProcedures</c> catalog.</param>
    /// <param name="page">The checked paging, search and sort values.</param>
    /// <param name="filters">The list's own filter parameters (an anonymous object), or null when it has none.</param>
    /// <returns>The page; <c>TotalCount</c> is 0 when the page is past the last row.</returns>
    public static async Task<PageResult<T>> QueryAsync<T>(IUnitOfWork unitOfWork, string procedure, PageArguments page, object? filters = null)
        where T : PagedRecord
    {
        var parameters = new DynamicParameters(filters);
        parameters.Add("Query", page.Query);
        parameters.Add("Skip", page.Skip);
        parameters.Add("Take", page.PageSize);
        parameters.Add("SortBy", page.SortBy);
        parameters.Add("SortDescending", page.SortDescending);

        var rows = (await unitOfWork.Connection.QueryAsync<T>(
            procedure,
            parameters,
            transaction: unitOfWork.Transaction,
            commandType: CommandType.StoredProcedure)).AsList();
        var totalCount = rows.Count == 0 ? 0 : rows[0].TotalCount;

        return new PageResult<T>
        {
            Items = rows,
            Page = page.Page,
            PageSize = page.PageSize,
            HasMore = page.Skip + rows.Count < totalCount,
            TotalCount = totalCount
        };
    }
}
