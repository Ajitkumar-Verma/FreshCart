import { useState } from "react";
import { toast } from "../features/toast";
export function useAction() {
  const [busy, setBusy] = useState(false);
  const [revision, setRevision] = useState(0);
  const run = async (operation, success) => {
    if (busy) return false;
    setBusy(true);
    try {
      await operation();
      toast.success(success);
      setRevision((value) => value + 1);
      return true;
    } catch (exception) {
      toast.error(exception.message);
      return false;
    } finally {
      setBusy(false);
    }
  };
  return {
    run,
    busy,
    revision,
    alert: null,
    setMessage: (message) => toast.show(message),
    setError: (message) => toast.error(message),
  };
}
