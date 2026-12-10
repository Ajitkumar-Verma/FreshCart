import { useCallback, useEffect, useRef, useState } from "react";
import { allApi } from "../apis/allApi";
import { authStorage } from "../apis/httpClient";

export function useNotifications(userId) {
  const revision = useRef(0);
  const [items, setItems] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const refresh = useCallback(async () => {
    if (!userId) return;
    const request = ++revision.current;
    setLoading(true);
    try {
      const result = await allApi.notifications.list();
      if (
        authStorage.read()?.userId === userId &&
        request === revision.current
      ) {
        setItems(result.data || []);
        setError("");
      }
    } catch (exception) {
      if (authStorage.read()?.userId === userId && request === revision.current)
        setError(exception.message);
    } finally {
      if (authStorage.read()?.userId === userId) setLoading(false);
    }
  }, [userId]);
  const markRead = useCallback(
    async (notificationId) => {
      revision.current++;
      const result = await allApi.notifications.read(notificationId);
      revision.current++;
      if (authStorage.read()?.userId === userId) {
        setItems((current) =>
          current.map((item) =>
            item.id === notificationId ? result.data : item,
          ),
        );
        setError("");
      }
    },
    [userId],
  );
  useEffect(() => {
    revision.current++;
    setItems([]);
    setError("");
    if (!userId) {
      setLoading(false);
      return;
    }
    refresh();
    const timer = setInterval(refresh, 30000);
    window.addEventListener("focus", refresh);
    return () => {
      clearInterval(timer);
      window.removeEventListener("focus", refresh);
    };
  }, [userId, refresh]);
  return {
    items,
    error,
    loading,
    refresh,
    markRead,
    unread: items.filter((item) => !item.readAt).length,
  };
}
