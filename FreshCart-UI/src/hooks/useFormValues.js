import { useState } from "react";

/** Controlled values for a form. `bind(key)` gives a field its name (API property), value and onChange. */
export function useFormValues(initial) {
  const [values, setValues] = useState(initial);
  const set = (key, value) => setValues((current) => ({ ...current, [key]: value }));
  return {
    values,
    setValues,
    set,
    bind: (key) => ({
      name: key,
      value: values[key] ?? "",
      onChange: (event) => set(key, event.target.value),
    }),
    bindCheck: (key) => ({
      name: key,
      checked: Boolean(values[key]),
      onChange: (event) => set(key, event.target.checked),
    }),
  };
}
