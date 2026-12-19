import { useResource } from "./useResource";

export function usePagedResource(path, query, options = {}) {
  const parameters = new URLSearchParams(
    Object.entries(query).filter(([, value]) => value !== "" && value != null && value !== false),
  );

  return useResource(path + (parameters.size ? "?" + parameters.toString() : ""), options);
}
