export function Button({
  variant = "primary",
  children,
  size = "medium",
  fullWidth = false,
  ...props
}) {
  return (
    <button
      className={`button button--${variant} button--${size}${fullWidth ? " button--block" : ""}`}
      {...props}
    >
      {children}
    </button>
  );
}
