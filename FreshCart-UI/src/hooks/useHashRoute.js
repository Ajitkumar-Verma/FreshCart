import { useCallback, useEffect, useRef, useState } from "react";
import { routes } from "../config/routes";

export function readRoute() {
  const query = new URLSearchParams(window.location.search);
  if (query.has("verificationToken") && query.has("verifyEmail"))
    return routes.verifyEmail;
  if (query.has("token") && query.has("email")) return routes.resetPassword;
  return (
    window.location.hash.slice(1) ||
    (window.location.pathname.endsWith("/reset-password")
      ? routes.resetPassword
      : routes.home)
  );
}

/** Hash-based routing: `navigate` pushes history, `replace` swaps the current entry. */
export function useHashRoute(onBeforeChange) {
  const [route, setRoute] = useState(readRoute);
  const current = useRef(route);
  const before = useRef(onBeforeChange);
  before.current = onBeforeChange;

  const show = useCallback((next) => {
    current.current = next;
    setRoute(next);
  }, []);
  const navigate = useCallback(
    (next) => {
      if (next === current.current) return;
      before.current?.(next);
      window.history.pushState({ route: next }, "", "#" + next);
      show(next);
    },
    [show],
  );
  const replace = useCallback(
    (next) => {
      if (next === current.current) return;
      window.history.replaceState({ route: next }, "", "#" + next);
      show(next);
    },
    [show],
  );
  useEffect(() => {
    const update = () => {
      const next = readRoute();
      before.current?.(next);
      show(next);
    };
    window.addEventListener("popstate", update);
    window.addEventListener("hashchange", update);
    return () => {
      window.removeEventListener("popstate", update);
      window.removeEventListener("hashchange", update);
    };
  }, [show]);

  return { route, navigate, replace };
}
