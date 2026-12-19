export function StatusChip({ tone = "neutral", children, dot = true }) {
  return (
    <span className={`chip chip--${tone}${dot ? " chip--dot" : ""}`}>{children}</span>
  );
}
