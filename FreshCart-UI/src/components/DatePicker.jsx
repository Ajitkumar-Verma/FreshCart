import { useRef } from "react";
import { translate } from "../translations";
import { Icon } from "./Icon";

/** Native date input with a calendar icon, an optional clear button and min / max limits. */
export function DatePicker({ type = "date", icon = "calendar", clearable = true, className = "", ...props }) {
  const input = useRef(null);
  const hasValue = props.value !== undefined ? Boolean(props.value) : undefined;
  const clear = () => {
    const element = input.current;
    if (!element) return;
    const setter = Object.getOwnPropertyDescriptor(HTMLInputElement.prototype, "value").set;
    setter.call(element, "");
    element.dispatchEvent(new Event("input", { bubbles: true }));
    element.focus();
  };
  return (
    <div className={`picker ${className}`.trim()}>
      <input ref={input} className="input picker__input" type={type} {...props} />
      <span className="picker__icon" aria-hidden="true">
        <Icon name={icon} size={18} />
      </span>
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
    </div>
  );
}
