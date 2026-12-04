import { useId, useState } from "react";
import { Icon } from "./Icon";
export function FilterPanel({ children, label = "Filters", active = false }) {
  const [open, setOpen] = useState(false), id = useId();
  return <div className="filter-panel"><button type="button" className={"button button--secondary filter-toggle " + (active ? "filter-toggle--active" : "")} aria-expanded={open} aria-controls={id} onClick={() => setOpen(!open)}><Icon name="filter" size={18} />{label}{active && <span className="filter-indicator" aria-label="Filters applied" />}</button><div id={id} className="filter-panel__content" hidden={!open}>{children}</div></div>;
}
