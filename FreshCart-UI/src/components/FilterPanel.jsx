import { useState } from "react";
import { translate } from "../translations";
import { Button } from "./Button";
import { Icon } from "./Icon";
import { Modal } from "./Modal";

export function FilterPanel({ children, label = translate("filter.label"), active = false, count = 0 }) {
  const [open, setOpen] = useState(false);
  const applied = active || count > 0;
  return (
    <div className="filter-panel">
      <button
        type="button"
        className={"button button--secondary filter-toggle" + (applied ? " filter-toggle--active" : "")}
        aria-haspopup="dialog"
        aria-expanded={open}
        onClick={() => setOpen(true)}
      >
        <Icon name="filter" size={18} />
        {label}
        {count > 0 ? (
          <span className="filter-count">{count}</span>
        ) : (
          active && <span className="filter-indicator" aria-label={translate("filter.applied")} />
        )}
      </button>
      {open && (
        <Modal
          title={label}
          size="sm"
          onClose={() => setOpen(false)}
          footer={<Button onClick={() => setOpen(false)}>{translate("common.done")}</Button>}
        >
          <div className="filter-dialog-fields">{typeof children === "function" ? children({ close: () => setOpen(false) }) : children}</div>
        </Modal>
      )}
    </div>
  );
}
