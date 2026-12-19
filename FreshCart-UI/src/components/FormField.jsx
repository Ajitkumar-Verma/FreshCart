import { cloneElement, isValidElement, useContext, useId } from "react";
import { translate } from "../translations";
import { FormValidation } from "./FormValidation";
export { Select } from "./Select";
export { DateTimePicker } from "./DateTimePicker";
export { DatePicker } from "./DatePicker";

const fieldLabels = {
  name: "Name",
  sku: "SKU",
  SKU: "SKU",
  unitName: "Unit",
  unitQuantity: "Quantity per pack",
  unitPrice: "Unit price (GST included)",
  currencyCode: "Currency",
  postalCode: "Postal code",
  deliveryFee: "Delivery fee",
  minimumOrder: "Minimum order amount",
  discountValue: "Discount value",
  startsAt: "Starts at",
  endsAt: "Ends at",
  usageLimit: "Usage limit",
  actorUserId: "Account ID",
  entityName: "Entity",
  action: "Action",
  fromDate: "From date",
  toDate: "To date",
  take: "Maximum results",
};

export function FormField({ label, hint, error, children, className = "", name }) {
  const generatedId = useId();
  const errors = useContext(FormValidation);
  const id = isValidElement(children) && children.props.id ? children.props.id : generatedId;
  const fieldName = (isValidElement(children) && children.props.name) || name;
  const message = error || (fieldName && errors[fieldName]) || errors[id];
  const descriptionId = id + "-description";
  const control = isValidElement(children)
    ? cloneElement(children, {
        id,
        name: children.props.name || name,
        "aria-describedby": hint || message ? descriptionId : children.props["aria-describedby"],
      })
    : children;

  return (
    <div className={`field ${className}`}>
      <label className="field__label" htmlFor={id}>{fieldLabels[label] || label}</label>
      {control}
      {(hint || message) && (
        <span id={descriptionId}>
          {hint && <small className="field__hint">{hint}</small>}
          {message && <small className="field__error" role="alert">{Array.isArray(message) ? message.join(" ") : message}</small>}
        </span>
      )}
    </div>
  );
}

export function TextInput(props) {
  return <input className="input" {...props} />;
}

export function TextArea(props) {
  return <textarea className="input textarea" {...props} />;
}

export function RichTextEditor({
  value,
  onChange,
  placeholder = translate("common.writeDescription"),
}) {
  return (
    <textarea
      className="input textarea rich-editor"
      value={value}
      onChange={(event) => onChange(event.target.value)}
      placeholder={placeholder}
    />
  );
}

export function MultiSelect({ options = [], value = [], onChange }) {
  return (
    <div className="multiselect">
      {options.map((option) => (
        <label className="check-row" key={option.value}>
          <input
            type="checkbox"
            checked={value.includes(option.value)}
            onChange={(event) =>
              onChange(
                event.target.checked
                  ? [...value, option.value]
                  : value.filter((item) => item !== option.value),
              )
            }
          />
          {option.label}
        </label>
      ))}
    </div>
  );
}

export function Checkbox({ label, ...props }) {
  return (
    <label className="check-row">
      <input type="checkbox" {...props} />
      {label}
    </label>
  );
}

export function RadioGroup({ name, options = [], value, onChange }) {
  return (
    <div className="radio-group">
      {options.map((option) => (
        <label className="check-row" key={option.value}>
          <input
            type="radio"
            name={name}
            value={option.value}
            checked={value === option.value}
            onChange={(event) => onChange(event.target.value)}
          />
          {option.label}
        </label>
      ))}
    </div>
  );
}
