import { detailFields } from "../config/detailFields";
import { translate } from "../translations";
import { displayText } from "../utils/presentation";

/** Detail field labels are translated through `mgmt.field.<label>`; unknown labels show as written. */
function fieldLabel(label) {
  const key = "mgmt.field." + label.toLowerCase().replace(/[^a-z0-9]+/g, "_");
  const text = translate(key);
  return text === key ? label : text;
}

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
          <dt>{fieldLabel(field.label)}</dt>
          <dd>{field.node ?? displayText(field.value)}</dd>
        </div>
      ))}
    </dl>
  ) : (
    <p className="muted">{translate("mgmt.common.noDetails")}</p>
  );
}
