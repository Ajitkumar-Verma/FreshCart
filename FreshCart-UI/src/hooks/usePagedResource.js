import { useResource } from "./useResource";

/**
 * Reads one page of a server-paged list. `path` null keeps the hook idle. Empty, null and false values are not sent.
 * Lists with their own search, sort and page-size state use `useListQuery`, which builds on this.
 */
export function usePagedResource(path, query, options = {}) {
  const parameters = new URLSearchParams(
    Object.entries(query).filter(([, value]) => value !== "" && value != null && value !== false),
  );

  return useResource(path ? path + (parameters.size ? "?" + parameters.toString() : "") : null, options);
}
