import { useEffect, useRef, useState } from "react";
import { lookupPolicy } from "../constants/lookup";

export function useLookupSearch(
  search,
  query,
  { scopeKey = "", enabled = true, allowEmpty = false } = {},
) {
  const searchRef = useRef(search);
  searchRef.current = search;
  const [state, setState] = useState({ items: [], loading: false, error: "" });
  const [revision, setRevision] = useState(0);
  const value = query.trim();
  const canSearch =
    enabled &&
    (value.length >= lookupPolicy.minimumQueryLength ||
      (allowEmpty && !value.length));
  useEffect(() => {
    let active = true;
    setState({ items: [], loading: canSearch, error: "" });
    if (!canSearch) return;
    const timer = setTimeout(() => {
      searchRef
        .current(value)
        .then((result) => {
          if (active)
            setState({
              items: result.data?.items || result.data || [],
              hasMore: Boolean(result.data?.hasMore),
              loading: false,
              error: "",
            });
        })
        .catch((exception) => {
          if (active)
            setState({ items: [], loading: false, error: exception.message });
        });
    }, lookupPolicy.debounceMs);
    return () => {
      active = false;
      clearTimeout(timer);
    };
  }, [value, scopeKey, canSearch, revision]);
  return {
    ...state,
    canSearch,
    refresh: () => setRevision((current) => current + 1),
  };
}
