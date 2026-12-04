const label = (key) => key.replace(/([A-Z])/g, " $1").replace(/^./, (letter) => letter.toUpperCase());
export function EntityDetails({ item }) {
  return <dl className="entity-details">{Object.entries(item).filter(([, value]) => value != null && typeof value !== "object").map(([key, value]) => <div key={key}><dt>{label(key)}</dt><dd>{typeof value === "boolean" ? value ? "Yes" : "No" : String(value)}</dd></div>)}</dl>;
}
