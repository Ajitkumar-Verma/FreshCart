import { useEffect, useRef, useState } from "react";
import { httpClient } from "../apis/httpClient";

export function useResource(path, { errorPage = true, delay = 0 } = {}) {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(Boolean(path));
  const [error, setError] = useState(null);
  const [revision, setRevision] = useState(0);
  const hasLoaded = useRef(false);

  useEffect(() => {
    if (!path) {
      setLoading(false);
      return undefined;
    }

    const controller = new AbortController();
    setLoading(true);
    setError(null);

    const timer = setTimeout(() => {
      httpClient.get(path, { signal: controller.signal, suppressErrorToast: true })
        .then((result) => {
          if (controller.signal.aborted) return;
          hasLoaded.current = true;
          setData(result.data);
        })
        .catch((failure) => {
          if (controller.signal.aborted) return;
          setError(failure);
          const status = failure.status ?? 0;
          if (errorPage && !hasLoaded.current && (status === 0 || status === 403 || status === 404 || status >= 500)) {
            window.dispatchEvent(new CustomEvent("freshcart:load-failed"));
          }
        })
        .finally(() => {
          if (!controller.signal.aborted) setLoading(false);
        });
    }, delay);

    return () => {
      clearTimeout(timer);
      controller.abort();
    };
  }, [path, revision, errorPage, delay]);

  return {
    data,
    loading,
    error,
    refresh: () => setRevision((value) => value + 1),
  };
}
