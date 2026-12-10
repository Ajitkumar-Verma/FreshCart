import { FormField, Select, TextArea, TextInput } from "../ui/FormField";
import { AccountFormActions } from "./AccountPageLayout";
import { gstStates } from "../../constants/gstStates";
export const blankAddress = {
  label: "Home",
  recipientName: "",
  phone: "",
  addressLine: "",
  city: "",
  postalCode: "",
  stateCode: "",
  deliveryInstructions: "",
  isDefault: false,
};
export function AddressForm({
  form,
  setForm,
  busy,
  onSubmit,
  onCancel,
  editing,
}) {
  const change = (key, value) => setForm({ ...form, [key]: value });
  return (
    <form className="form-card" onSubmit={onSubmit}>
      <fieldset className="dialog-fieldset" disabled={busy}>
        <div className="form-grid">
          {[
            ["label", "Label", 60, "off"],
            ["recipientName", "Recipient", 160, "name"],
            ["phone", "Phone", 30, "tel"],
            ["city", "City", 100, "address-level2"],
            ["postalCode", "Postal code", 20, "postal-code"],
          ].map(([key, label, maxLength, autoComplete]) => (
            <FormField key={key} label={label}>
              <TextInput
                type={key === "phone" ? "tel" : "text"}
                required
                maxLength={maxLength}
                autoComplete={autoComplete}
                value={form[key]}
                onChange={(event) => change(key, event.target.value)}
              />
            </FormField>
          ))}
        </div>
        <FormField
          label="State / Union territory"
          hint="Used for the GST breakdown on your order."
        >
          <Select
            required
            autoComplete="address-level1"
            value={form.stateCode}
            onChange={(event) => change("stateCode", event.target.value)}
            options={gstStates}
          />
        </FormField>
        <FormField label="Address line">
          <TextInput
            required
            maxLength={300}
            autoComplete="street-address"
            value={form.addressLine}
            onChange={(event) => change("addressLine", event.target.value)}
          />
        </FormField>
        <FormField
          label="Delivery instructions"
          hint="Optional. Shared with the shop fulfilling your order, such as a gate or handoff note."
        >
          <TextArea
            maxLength={500}
            value={form.deliveryInstructions || ""}
            onChange={(event) =>
              change("deliveryInstructions", event.target.value)
            }
          />
        </FormField>
        <label className="check-row">
          <input
            type="checkbox"
            checked={form.isDefault}
            onChange={(event) => change("isDefault", event.target.checked)}
          />
          Make this my default address
        </label>
        <AccountFormActions
          busy={busy}
          label={editing ? "Save address" : "Add address"}
          onCancel={onCancel}
        />
      </fieldset>
    </form>
  );
}
