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

export function FormField({ label, hint, error, children, className = "" }) {
  return (
    <label className={`field ${className}`}>
      <span className="field__label">{fieldLabels[label] || label}</span>
      {children}
      {hint && <small className="field__hint">{hint}</small>}
      {error && <small className="field__error">{error}</small>}
    </label>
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
  placeholder = "Write a description...",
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

export function DateTimePicker(props) {
  return <input className="input" type="datetime-local" {...props} />;
}

export function Select({ options = [], placeholder = "Select...", ...props }) {
  return (
    <select className="input" {...props}>
      <option value="">{placeholder}</option>
      {options.map((option) => (
        <option key={option.value} value={option.value}>
          {option.label}
        </option>
      ))}
    </select>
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
