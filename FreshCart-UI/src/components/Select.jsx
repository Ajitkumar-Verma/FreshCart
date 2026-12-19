import { Children, isValidElement, useEffect, useId, useRef, useState } from "react";
import { translate } from "../translations/index.js";
import { Icon } from "./Icon";


function optionText(children) {
  return Children.toArray(children)
    .map((child) => isValidElement(child) ? optionText(child.props.children) : String(child))
    .join("");
}

function searchableText(value) {
  return String(value).normalize("NFD").replace(/[\u0300-\u036f]/g, "").toLowerCase();
}

export function Select({
  renderOption,
  options = [],
  children,
  placeholder,
  value,
  defaultValue,
  onChange,
  onInvalid,
  id,
  disabled,
  prefix,
  ...props
}) {
  const generatedId = useId();
  const controlId = id || generatedId;
  const listId = controlId + "-options";
  const container = useRef(null);
  const native = useRef(null);
  const trigger = useRef(null);
  const search = useRef(null);
  const [open, setOpen] = useState(false);
  const [query, setQuery] = useState("");
  const [active, setActive] = useState(0);
  const [selected, setSelected] = useState(String(defaultValue ?? ""));
  const [popupStyle, setPopupStyle] = useState({});

  const optionElements = children || [
    <option key="" value="">{placeholder ?? translate("common.select")}</option>,
    ...options.map((option) => (
      <option key={option.value} value={option.value} disabled={option.disabled}>
        {option.label}
      </option>
    )),
  ];
  const choices = Children.toArray(optionElements)
    .filter(isValidElement)
    .map((option) => ({
      value: String(option.props.value ?? optionText(option.props.children)),
      label: optionText(option.props.children),
      disabled: Boolean(option.props.disabled),
    }));
  const current = String(value ?? selected);
  const label = choices.find((option) => option.value === current)?.label ||
    placeholder || translate("common.select");
  const matches = choices.filter((option) =>
    searchableText(option.label).includes(searchableText(query)),
  );

  useEffect(() => {
    if (!open) return undefined;
    search.current?.focus();
    const close = (event) => {
      if (!container.current?.contains(event.target)) setOpen(false);
    };
    const reposition = (event) => {
      if (event?.target instanceof Node && container.current?.contains(event.target)) return;
      place();
    };
    document.addEventListener("pointerdown", close);
    window.addEventListener("resize", reposition);
    window.addEventListener("scroll", reposition, true);

    return () => {
      document.removeEventListener("pointerdown", close);
      window.removeEventListener("resize", reposition);
      window.removeEventListener("scroll", reposition, true);
    };
  }, [open]);

  useEffect(() => {
    const form = native.current?.form;
    if (!form) return undefined;
    const reset = () => setTimeout(() => setSelected(native.current?.value || ""), 0);
    form.addEventListener("reset", reset);

    return () => form.removeEventListener("reset", reset);
  }, []);

  const place = () => {
    const rect = trigger.current?.getBoundingClientRect();
    if (!rect) return;
    const below = window.innerHeight - rect.bottom - 12;
    const above = rect.top - 12;
    const flip = below < 200 && above > below;
    const room = Math.max(140, Math.min(320, flip ? above : below));
    setPopupStyle({
      left: rect.left,
      width: rect.width,
      maxHeight: room,
      ...(flip ? { bottom: window.innerHeight - rect.top + 4 } : { top: rect.bottom + 4 }),
    });
  };

  const show = () => {
    setQuery("");
    setActive(0);
    place();
    setOpen(true);
  };

  const choose = (option) => {
    if (!option || option.disabled || !native.current) return;
    const setter = Object.getOwnPropertyDescriptor(HTMLSelectElement.prototype, "value").set;
    setter.call(native.current, option.value);
    native.current.dispatchEvent(new Event("change", { bubbles: true }));
    setOpen(false);
    trigger.current?.focus();
  };

  const handleKeys = (event) => {
    if (event.key === "Escape") {
      event.preventDefault();
      setOpen(false);
      trigger.current?.focus();
    } else if (event.key === "ArrowDown" || event.key === "ArrowUp") {
      event.preventDefault();
      const direction = event.key === "ArrowDown" ? 1 : -1;
      setActive((index) => Math.max(0, Math.min(matches.length - 1, index + direction)));
    } else if (event.key === "Enter") {
      event.preventDefault();
      choose(matches[active]);
    }
  };

  return (
    <div
      className="search-select"
      ref={container}
      onBlur={(event) => {
        if (!event.currentTarget.contains(event.relatedTarget)) setOpen(false);
      }}
    >
      <select
        {...props}
        ref={native}
        id={controlId + "-native"}
        className="search-select__native"
        tabIndex={-1}
        aria-hidden="true"
        disabled={disabled}
        value={value}
        defaultValue={defaultValue}
        onChange={(event) => {
          if (value === undefined) setSelected(event.target.value);
          onChange?.(event);
        }}
        onInvalid={(event) => {
          onInvalid?.(event);
          event.preventDefault();
          trigger.current?.focus();
        }}
      >
        {optionElements}
      </select>
      <button
        ref={trigger}
        id={controlId}
        type="button"
        className="input search-select__trigger"
        data-empty={current === "" ? "true" : undefined}
        disabled={disabled}
        aria-haspopup="listbox"
        aria-expanded={open}
        aria-controls={open ? listId : undefined}
        aria-label={props["aria-label"]}
        aria-labelledby={props["aria-labelledby"]}
        aria-describedby={props["aria-describedby"]}
        onClick={() => open ? setOpen(false) : show()}
        onKeyDown={(event) => {
          if (event.key === "ArrowDown" || event.key === "ArrowUp") {
            event.preventDefault();
            show();
          }
        }}
      >
        {prefix && <span className="search-select__prefix" aria-hidden="true">{prefix}</span>}
        <span className="search-select__value">{renderOption && current ? renderOption(current, label) : label}</span>
        <Icon name="chevron" size={18} />
      </button>
      {open && (
        <div className="search-select__popup" style={popupStyle}>
          <input
            ref={search}
            type="search"
            className="input"
            role="combobox"
            aria-expanded="true"
            aria-controls={listId}
            aria-activedescendant={matches[active] ? listId + "-" + active : undefined}
            aria-label={translate("common.search")}
            placeholder={translate("common.search")}
            value={query}
            onChange={(event) => {
              setQuery(event.target.value);
              setActive(0);
            }}
            onKeyDown={handleKeys}
          />
          <ul id={listId} role="listbox">
            {matches.map((option, index) => (
              <li
                key={option.value}
                id={listId + "-" + index}
                role="option"
                aria-selected={option.value === current}
                className={index === active ? "search-select__active" : ""}
                onMouseDown={(event) => event.preventDefault()}
                onClick={() => choose(option)}
              >
                {renderOption ? renderOption(option.value, option.label) : option.label}
              </li>
            ))}
          </ul>
          {!matches.length && <p>{translate("common.noMatches")}</p>}
        </div>
      )}
    </div>
  );
}
