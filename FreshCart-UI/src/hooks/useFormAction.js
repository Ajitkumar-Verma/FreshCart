import { toast } from "../utils/toast";
import { useFormSubmit } from "./useFormSubmit";

/**
 * Save handler for modal forms: `run(operation, successText)` toasts the result on success, keeps the failure
 * message inside the form (`error`) and exposes the API's per-field messages (`fieldErrors`).
 */
export function useFormAction() {
  const form = useFormSubmit();
  const run = async (operation, successText) => {
    const ok = await form.submit(operation);
    if (ok && successText) toast.success(successText);
    return ok;
  };
  return { run, busy: form.busy, error: form.error, fieldErrors: form.fieldErrors };
}
