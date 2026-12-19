/** Small dependency-free SVG bar chart. `data` is [{ label, value }]; `format` renders the value labels. */
export function BarChart({ data, title, format = (value) => String(value) }) {
  const rows = data.filter((row) => Number.isFinite(Number(row.value)));
  const max = Math.max(...rows.map((row) => Math.abs(Number(row.value))), 1);
  const rowHeight = 44;
  const height = rows.length * rowHeight + 8;
  return (
    <figure className="bar-chart">
      {title && <figcaption>{title}</figcaption>}
      <div className="bar-chart__plot" style={{ height }}>
      <svg
        viewBox={`0 0 100 ${height}`} height={height}
        preserveAspectRatio="none"
        role="img"
        aria-label={[title, ...rows.map((row) => `${row.label}: ${format(row.value)}`)].filter(Boolean).join(", ")}
        className="bar-chart__svg"
      >
        {rows.map((row, index) => {
          const width = (Math.abs(Number(row.value)) / max) * 100;
          return (
            <rect
              key={row.label}
              x="0"
              y={index * rowHeight + 24}
              width={Math.max(width, 0.8)}
              height="12"
              rx="3"
              className="bar-chart__bar"
            />
          );
        })}
      </svg>
      <ul className="bar-chart__labels" aria-hidden="true">
        {rows.map((row) => (
          <li key={row.label} style={{ height: rowHeight }}>
            <span>{row.label}</span>
            <strong>{format(row.value)}</strong>
          </li>
        ))}
      </ul>
      </div>
    </figure>
  );
}
