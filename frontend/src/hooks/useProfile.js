import { useEffect, useState } from "react";
import { freshcartApi } from "../apis/freshcartApi";
import { profileEvents } from "../features/profileEvents";

export function useProfile() {
  const [profile, setProfile] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  useEffect(() => {
    let active = true,
      revision = 0;
    const load = async () => {
      const request = ++revision;
      try {
        const result = await freshcartApi.getProfile();
        if (active && request === revision) {
          setProfile(result.data);
          setError("");
        }
      } catch (exception) {
        if (active && request === revision) setError(exception.message);
      } finally {
        if (active && request === revision) setLoading(false);
      }
    };
    load();
    const unsubscribe = profileEvents.subscribe(load);
    return () => {
      active = false;
      unsubscribe();
    };
  }, []);
  return { profile, loading, error };
}
