import { useState } from "react";
import { FormValidation } from "./FormValidation";

function fieldKey(element) {
  return element.name || element.id?.replace(/-native$/, "");
}

export function ValidatedForm({ errors = {}, onSubmit, onChangeCapture, children, ...props }) {
  const [localErrors, setLocalErrors] = useState({});

  const submit = (event) => {
    const fields = Array.from(event.currentTarget.elements);
    const invalid = fields.filter((field) => field.willValidate && !field.validity.valid);
    const next = {};

    invalid.forEach((field) => {
      const key = fieldKey(field);
      if (key) next[key] = field.validationMessage;
    });

    setLocalErrors(next);
    if (invalid.length) {
      event.preventDefault();
      const first = invalid[0];
      if (first.classList.contains("search-select__native")) {
        document.getElementById(first.id.replace(/-native$/, ""))?.focus();
      } else {
        first.focus();
      }
      return;
    }

    onSubmit?.(event);
  };

  const change = (event) => {
    const key = fieldKey(event.target);
    if (key) {
      setLocalErrors((current) => {
        if (!(key in current)) return current;
        const next = { ...current };
        delete next[key];
        return next;
      });
    }
    onChangeCapture?.(event);
  };

  return (
    <FormValidation.Provider value={{ ...errors, ...localErrors }}>
      <form {...props} noValidate onSubmit={submit} onChangeCapture={change}>
        {children}
      </form>
    </FormValidation.Provider>
  );
}
