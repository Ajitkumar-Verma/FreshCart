import { useCallback, useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { authStorage } from "../apis/httpClient";

export function useNotifications(userId) {
  const [items, setItems] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const refresh = useCallback(async () => {
    if (!userId) return;
    setLoading(true);
    try {
      const result = await allApi.notifications.list();
      if (authStorage.read()?.userId === userId) { setItems(result.data || []); setError(""); }
    } catch (exception) { if (authStorage.read()?.userId === userId) setError(exception.message); }
    finally { if (authStorage.read()?.userId === userId) setLoading(false); }
  }, [userId]);
  useEffect(() => {
    setItems([]); setError("");
    if (!userId) { setLoading(false); return; }
    refresh();
    const timer = setInterval(refresh, 30000);
    window.addEventListener("focus", refresh);
    return () => { clearInterval(timer); window.removeEventListener("focus", refresh); };
  }, [userId, refresh]);
  return { items, error, loading, refresh, unread: items.filter((item) => !item.readAt).length };
}
