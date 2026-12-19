import { useEffect, useRef, useState } from "react";
import { translate } from "../translations";
import { Icon } from "./Icon";

export function ActionMenu({ label = "", actions }) {
  const [open, setOpen] = useState(false),
    [position, setPosition] = useState({}),
    ref = useRef(null);
  useEffect(() => {
    const dismiss = (event) => {
      if (!ref.current?.contains(event.target)) setOpen(false);
    };
    const escape = (event) => {
      if (event.key === "Escape") {
        event.preventDefault();
        event.stopPropagation();
        setOpen(false);
        ref.current?.querySelector("button")?.focus();
      }
    };
    const close = () => setOpen(false);
    if (open) {
      document.addEventListener("pointerdown", dismiss);
      document.addEventListener("keydown", escape);
      window.addEventListener("resize", close);
      window.addEventListener("scroll", close, true);
    }
    return () => {
      document.removeEventListener("pointerdown", dismiss);
      document.removeEventListener("keydown", escape);
      window.removeEventListener("resize", close);
      window.removeEventListener("scroll", close, true);
    };
  }, [open]);
  const items = actions.filter(Boolean).filter((action) => !action.hidden);
  if (!items.length) return null;
  return (
    <div
      className="row-menu"
      ref={ref}
      onClick={(event) => event.stopPropagation()}
    >
      <button
        type="button"
        className="row-menu__trigger"
        aria-label={translate("actions.for", { name: label })}
        aria-haspopup="menu"
        aria-expanded={open}
        onClick={() => {
          const rect = ref.current.getBoundingClientRect();
          const height = items.length * 44 + 12;
          const room = window.innerHeight - rect.bottom;
          setPosition({
            left: Math.max(8, Math.min(window.innerWidth - 208, rect.right - 200)),
            top: room > height ? rect.bottom + 4 : Math.max(8, rect.top - height - 4),
          });
          setOpen(!open);
        }}
      >
        <Icon name="more" size={20} />
      </button>
      {open && (
        <div className="row-menu__list" role="menu" style={position}>
          {items.map((action) => (
            <button
              key={action.label}
              type="button"
              role="menuitem"
              className={action.danger ? "danger-text" : ""}
              disabled={action.disabled}
              onClick={() => {
                setOpen(false);
                action.onClick();
              }}
            >
              {action.label}
            </button>
          ))}
        </div>
      )}
    </div>
  );
}
