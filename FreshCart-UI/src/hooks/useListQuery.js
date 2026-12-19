import { useCallback, useEffect, useState } from "react";
import { usePagedResource } from "./usePagedResource";

export const pageSizes = [10, 20, 50, 100];

/**
 * State and data of one server-paged list: page, page size, search text (debounced), sort key and direction, and the
 * feature's own filters. Page 1 is used again whenever the search, sort, page size or filters change, a response that
 * arrives after a newer request is dropped (useResource aborts it), and the rows already on screen stay while the next
 * page loads. Pass `path = null` to stay idle. `server` is the prop object `DataTable` takes for its server mode.
 *
 * @param {string|null} path A paged route such as "/api/users/page".
 * @param {{ filters?: object, sort?: string, direction?: string, pageSize?: number, delay?: number, errorPage?: boolean }} options
 */
export function useListQuery(path, { filters = {}, sort: initialSort = "", direction: initialDirection = "asc", pageSize: initialPageSize = 20, delay = 300, errorPage = true } = {}) {
  const [text, setText] = useState("");
  const [query, setQuery] = useState("");
  const [order, setOrder] = useState({ sort: initialSort, direction: initialSort ? initialDirection : "" });
  const [size, setSize] = useState(initialPageSize);

  useEffect(() => {
    const timer = setTimeout(() => setQuery(text.trim()), delay);
    return () => clearTimeout(timer);
  }, [text, delay]);

  const key = JSON.stringify([query, order.sort, order.direction, size, filters]);
  const [pageState, setPageState] = useState({ page: 1, key });
  // A new search, sort, page size or filter value starts again at page 1 (state adjusted while rendering, before any request).
  if (pageState.key !== key) setPageState({ page: 1, key });
  const page = pageState.key === key ? pageState.page : 1;
  const resource = usePagedResource(
    path,
    { ...filters, page, pageSize: size, query, sort: order.sort, direction: order.sort ? order.direction : "" },
    { errorPage },
  );
  const data = resource.data;
  const items = data?.items ?? [];
  const totalCount = data?.totalCount ?? 0;

  const setPage = useCallback((value) => setPageState({ page: value, key }), [key]);

  // A page past the end (for example the last row of the last page was deleted) falls back to page 1.
  useEffect(() => {
    if (data && !resource.loading && !items.length && page > 1) setPage(1);
  }, [data, resource.loading, items.length, page, setPage]);

  const setSort = (sort, direction) => setOrder({ sort: sort || initialSort, direction: sort ? direction : initialSort ? initialDirection : "" });

  return {
    items,
    totalCount,
    hasMore: Boolean(data?.hasMore),
    page,
    pageSize: size,
    query: text,
    sort: order.sort,
    direction: order.direction,
    loading: resource.loading,
    error: resource.error,
    reload: resource.refresh,
    setQuery: setText,
    setSort,
    setPage,
    setPageSize: setSize,
    server: {
      page,
      pageSize: size,
      totalCount,
      hasMore: Boolean(data?.hasMore),
      query: text,
      sort: order.sort,
      direction: order.direction,
      loading: resource.loading,
      onQueryChange: setText,
      onSortChange: setSort,
      onPageChange: setPage,
      onPageSizeChange: setSize,
    },
  };
}
