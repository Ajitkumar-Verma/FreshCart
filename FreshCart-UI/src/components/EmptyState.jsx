import { translate } from "../translations";
import { Icon } from "./Icon";

export function EmptyState({ title = translate("common.noData"), hint, icon = "inbox", children }) {
  return (
    <div className="empty-state" role="status">
      <span className="empty-state__icon" aria-hidden="true">
        <Icon name={icon} size={28} />
      </span>
      <strong>{title}</strong>
      {hint && <p>{hint}</p>}
      {children}
    </div>
  );
}
