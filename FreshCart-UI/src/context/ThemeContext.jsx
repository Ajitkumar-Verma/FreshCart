import { createContext, useCallback, useContext, useEffect, useMemo, useState } from "react";

const storageKey = "freshcart.theme";
const ThemeContext = createContext({ mode: "system", resolved: "light", setMode() {}, toggle() {} });

function readMode() {
  try {
    const value = localStorage.getItem(storageKey);
    return value === "light" || value === "dark" ? value : "system";
  } catch {
    return "system";
  }
}

function systemTheme() {
  return window.matchMedia?.("(prefers-color-scheme: dark)").matches ? "dark" : "light";
}

function apply(mode) {
  const resolved = mode === "system" ? systemTheme() : mode;
  document.documentElement.dataset.theme = resolved;
  document.documentElement.style.colorScheme = resolved;
  document.querySelector('meta[name="theme-color"]')?.setAttribute("content", resolved === "dark" ? "#0d1712" : "#fbf8ef");
  return resolved;
}

/** Runs before the first render so the page never flashes the wrong theme. */
export function applyInitialTheme() {
  apply(readMode());
}

export function ThemeProvider({ children }) {
  const [mode, setModeState] = useState(readMode);
  const [resolved, setResolved] = useState(() => apply(readMode()));

  useEffect(() => {
    setResolved(apply(mode));
    if (mode !== "system") return undefined;
    const query = window.matchMedia("(prefers-color-scheme: dark)");
    const changed = () => setResolved(apply("system"));
    query.addEventListener("change", changed);
    return () => query.removeEventListener("change", changed);
  }, [mode]);

  const setMode = useCallback((next) => {
    try {
      if (next === "system") localStorage.removeItem(storageKey);
      else localStorage.setItem(storageKey, next);
    } catch {
      /* The choice still applies for this visit. */
    }
    setModeState(next);
  }, []);
  const toggle = useCallback(() => setMode(resolved === "dark" ? "light" : "dark"), [resolved, setMode]);
  const value = useMemo(() => ({ mode, resolved, setMode, toggle }), [mode, resolved, setMode, toggle]);
  return <ThemeContext.Provider value={value}>{children}</ThemeContext.Provider>;
}

export function useTheme() {
  return useContext(ThemeContext);
}
