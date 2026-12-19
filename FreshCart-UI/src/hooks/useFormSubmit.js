import { useCallback, useRef, useState } from "react";

/** Runs a form save: tracks busy, keeps the message to show inside the form and the API's field messages. */
export function useFormSubmit() {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [fieldErrors, setFieldErrors] = useState({});
  const running = useRef(false);

  const submit = useCallback(async (operation) => {
    if (running.current) return false;
    running.current = true;
    setBusy(true);
    setError("");
    setFieldErrors({});
    try {
      await operation();
      return true;
    } catch (exception) {
      setError(exception?.message || "");
      setFieldErrors(exception?.fieldErrors || {});
      return false;
    } finally {
      running.current = false;
      setBusy(false);
    }
  }, []);

  return { busy, error, fieldErrors, submit, setError };
}
