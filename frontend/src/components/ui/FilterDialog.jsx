import { useState } from "react";
import { Icon } from "./Icon";
import { Modal } from "./Modal";
export function FilterDialog({ children, label = "Filters", active = false }) {
  const [open, setOpen] = useState(false);
  return (
    <div className="filter-panel">
      <button
        type="button"
        className={
          "button button--secondary filter-toggle " +
          (active ? "filter-toggle--active" : "")
        }
        aria-haspopup="dialog"
        aria-expanded={open}
        onClick={() => setOpen(true)}
      >
        <Icon name="filter" size={18} />
        {label}
        {active && (
          <span className="filter-indicator" aria-label="Filters applied" />
        )}
      </button>
      {open && (
        <Modal title={label} onClose={() => setOpen(false)}>
          <div className="filter-dialog-fields" onSubmit={() => setOpen(false)}>
            {children}
          </div>
        </Modal>
      )}
    </div>
  );
}
