import { useRef, useState } from "react";
import { translate } from "../translations";
import { CalendarDialog } from "./CalendarDialog";
import { Icon } from "./Icon";

/**
 * Date input with a calendar icon, an optional clear button and min / max limits. The real input stays in the form
 * (typing, validation and onChange work as usual); clicking the field or the icon opens an app calendar dialog for
 * date and datetime-local, and the browser's own picker for time.
 */
export function DatePicker({ type = "date", icon = "calendar", clearable = true, className = "", onClick, ...props }) {
  const input = useRef(null);
  const [open, setOpen] = useState(false);
  const ownCalendar = type === "date" || type === "datetime-local";
  const openCalendar = () => {
    const element = input.current;
    if (!element || element.disabled || element.readOnly) return;
    if (ownCalendar) {
      setOpen(true);
      return;
    }
    try {
      element.showPicker();
    } catch {
      // Browsers without showPicker (or without a user gesture) keep the typed entry.
    }
  };
  const hasValue = props.value !== undefined ? Boolean(props.value) : undefined;
  const setValue = (next) => {
    const element = input.current;
    if (!element) return;
    const setter = Object.getOwnPropertyDescriptor(HTMLInputElement.prototype, "value").set;
    setter.call(element, next);
    element.dispatchEvent(new Event("input", { bubbles: true }));
    element.focus();
  };
  const clear = () => setValue("");
  return (
    <div className={`picker ${className}`.trim()}>
      <input
        ref={input}
        className="input picker__input"
        type={type}
        {...props}
        onClick={(event) => {
          onClick?.(event);
          openCalendar();
        }}
      />
      <button
        type="button"
        className="picker__icon"
        aria-label={translate("picker.open")}
        disabled={props.disabled}
        onClick={openCalendar}
      >
        <Icon name={icon} size={18} />
      </button>
      {clearable && !props.required && !props.disabled && hasValue !== false && (
        <button
          type="button"
          className="picker__clear"
          aria-label={translate("picker.clear")}
          onClick={clear}
        >
          <Icon name="close" size={16} />
        </button>
      )}
      {open && (
        <CalendarDialog
          value={input.current?.value || ""}
          min={props.min}
          max={props.max}
          includeTime={type === "datetime-local"}
          clearable={clearable && !props.required}
          onClose={() => setOpen(false)}
          onPick={(next) => {
            setOpen(false);
            setValue(next);
          }}
        />
      )}
    </div>
  );
}
