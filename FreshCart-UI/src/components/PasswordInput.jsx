import { useState } from "react";
import { translate } from "../translations/index.js";

/** Password field with a show / hide control. Props go to the input so FormField can wire id, name and messages. */
export function PasswordInput({ className = "", ...props }) {
  const [visible, setVisible] = useState(false);

  return (
    <div className="password-input">
      <input {...props} className={("input " + className).trim()} type={visible ? "text" : "password"} />
      <button
        type="button"
        className="password-input__toggle"
        aria-pressed={visible}
        aria-label={translate(visible ? "store.password.hide" : "store.password.show")}
        onClick={() => setVisible((current) => !current)}
      >
        <svg width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.8" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true" focusable="false">
          {visible ? (
            <path d="M17.9 17.9A10.1 10.1 0 0 1 12 20C5.6 20 2 12 2 12a18 18 0 0 1 4.1-5.3 M9.9 4.2A9.8 9.8 0 0 1 12 4c6.4 0 10 8 10 8a18 18 0 0 1-2.2 3.2 M14.1 14.1a3 3 0 1 1-4.2-4.2 M2 2l20 20" />
          ) : (
            <path d="M2 12s3.6-7 10-7 10 7 10 7-3.6 7-10 7S2 12 2 12Z M12 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6Z" />
          )}
        </svg>
      </button>
    </div>
  );
}
