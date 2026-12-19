import { Icon } from "./Icon";

const icons = { info: "info", success: "success", warning: "alert", error: "alert" };

export function Alert({ type = "info", children, className = "" }) {
  return (
    <div className={`alert alert--${type} ${className}`.trim()} role={type === "error" ? "alert" : "status"}>
      <Icon name={icons[type] || "info"} size={20} />
      <div className="alert__body">{children}</div>
    </div>
  );
}
