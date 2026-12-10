import { detailFields } from "../../constants/detailFields";
import { displayText } from "../../utils/presentation";
export function EntityDetails({ item, fields = detailFields }) {
  const values = fields
    .map((field) => ({ label: field.label, value: field.value(item) }))
    .filter(
      (field) =>
        field.value != null &&
        field.value !== "" &&
        typeof field.value !== "boolean",
    );
  return values.length ? (
    <dl className="entity-details">
      {values.map((field) => (
        <div key={field.label}>
          <dt>{field.label}</dt>
          <dd>{displayText(field.value)}</dd>
        </div>
      ))}
    </dl>
  ) : (
    <p className="muted">
      No additional details are available for this record.
    </p>
  );
}
