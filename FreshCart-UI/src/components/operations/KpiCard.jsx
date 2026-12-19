import { Icon } from "../Icon";

/** One headline number on the overview. Becomes a link-like button when `onClick` is given. */
export function KpiCard({ icon, label, value, hint, tone = "neutral", loading = false, onClick }) {
  const Tag = onClick ? "button" : "div";
  return (
    <Tag
      type={onClick ? "button" : undefined}
      className={`kpi-card kpi-card--${tone}${onClick ? " kpi-card--action" : ""}`}
      onClick={onClick}
      aria-busy={loading || undefined}
    >
      <span className="kpi-card__icon" aria-hidden="true">
        <Icon name={icon} size={22} />
      </span>
      <span className="kpi-card__label">{label}</span>
      <strong className={"kpi-card__value" + (loading ? " is-loading" : "")}>{loading ? "…" : value}</strong>
      {hint && <small className="kpi-card__hint">{hint}</small>}
    </Tag>
  );
}
