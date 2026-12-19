import { Icon } from "./Icon";

export function Button({
  variant = "primary",
  children,
  size = "medium",
  fullWidth = false,
  loading = false,
  icon,
  className = "",
  disabled,
  type = "button",
  ...props
}) {
  return (
    <button
      type={type}
      className={`button button--${variant} button--${size}${fullWidth ? " button--block" : ""}${loading ? " is-loading" : ""} ${className}`.trim()}
      disabled={disabled || loading}
      aria-busy={loading || undefined}
      {...props}
    >
      {loading ? <span className="spinner spinner--inline" aria-hidden="true" /> : icon && <Icon name={icon} size={18} />}
      {children}
    </button>
  );
}
