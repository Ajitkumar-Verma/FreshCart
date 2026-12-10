import { useEffect, useRef, useState } from "react";
export function ActionMenu({ label = "Row", actions }) {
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
    if (open) {
      document.addEventListener("pointerdown", dismiss);
      document.addEventListener("keydown", escape);
    }
    return () => {
      document.removeEventListener("pointerdown", dismiss);
      document.removeEventListener("keydown", escape);
    };
  }, [open]);
  return (
    <div
      className="row-menu"
      ref={ref}
      onClick={(event) => event.stopPropagation()}
    >
      <button
        type="button"
        className="row-menu__trigger"
        aria-label={"Actions for " + label}
        aria-expanded={open}
        onClick={() => {
          const rect = ref.current.getBoundingClientRect();
          const height = actions.filter(Boolean).length * 42 + 12;
          setPosition({
            left: Math.max(
              8,
              Math.min(window.innerWidth - 178, rect.right - 170),
            ),
            top:
              rect.bottom + height < window.innerHeight
                ? rect.bottom
                : Math.max(8, rect.top - height),
          });
          setOpen(!open);
        }}
      >
        ⋮
      </button>
      {open && (
        <div className="row-menu__list" style={position}>
          {actions.filter(Boolean).map((action) => (
            <button
              key={action.label}
              type="button"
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
