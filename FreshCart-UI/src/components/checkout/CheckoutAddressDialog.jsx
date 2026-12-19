import { useState } from "react";
import { allApi } from "../../api/allApi";
import { gstStates } from "../../config/gstStates";
import { useAction } from "../../hooks/useAction";
import { translate } from "../../translations/index.js";
import { Alert } from "../Alert";
import { Button } from "../Button";
import { Checkbox, FormField, Select, TextArea, TextInput } from "../FormField";
import { Modal } from "../Modal";
import { ValidatedForm } from "../ValidatedForm";

const blankAddress = {
  label: "",
  recipientName: "",
  phone: "",
  addressLine: "",
  city: "",
  postalCode: "",
  stateCode: "",
  deliveryInstructions: "",
  isDefault: false,
};
const states = gstStates.map((state) => (Array.isArray(state) ? { value: state[0], label: state[1] } : state));
const fields = [
  ["label", 60, "off", "text"],
  ["recipientName", 160, "name", "text"],
  ["phone", 30, "tel", "tel"],
  ["city", 100, "address-level2", "text"],
  ["postalCode", 20, "postal-code", "text"],
];

/** Add or edit a delivery address without leaving checkout. onSaved(address) receives the API result. */
export function CheckoutAddressDialog({ address = null, onClose, onSaved }) {
  const action = useAction();
  const [form, setForm] = useState(() =>
    Object.fromEntries(Object.keys(blankAddress).map((key) => [key, address?.[key] ?? blankAddress[key]])),
  );
  const change = (key, value) => setForm((current) => ({ ...current, [key]: value }));

  const save = async (event) => {
    event.preventDefault();
    let saved = null;
    const done = await action.run(
      async () => {
        const result = address
          ? await allApi.addresses.update(address.id, form)
          : await allApi.addresses.create(form);
        saved = result?.data;
      },
      translate(address ? "store.address.updated" : "store.address.added"),
    );
    if (done) {
      await onSaved(saved?.id ? saved : address);
      onClose();
    }
  };

  return (
    <Modal
      title={translate(address ? "store.address.editTitle" : "store.address.addTitle")}
      onClose={onClose}
      busy={action.busy}
    >
      <ValidatedForm errors={action.fieldErrors} onSubmit={save}>
        <fieldset className="dialog-fieldset" disabled={action.busy}>
          <div className="form-grid">
            {fields.map(([key, maxLength, autoComplete, type]) => (
              <FormField key={key} label={translate("store.address." + key)}>
                <TextInput
                  name={key}
                  type={type}
                  inputMode={key === "phone" ? "tel" : undefined}
                  required
                  maxLength={maxLength}
                  autoComplete={autoComplete}
                  value={form[key]}
                  onChange={(event) => change(key, event.target.value)}
                />
              </FormField>
            ))}
            <FormField label={translate("store.address.stateCode")} hint={translate("store.address.stateHint")}>
              <Select
                name="stateCode"
                required
                autoComplete="address-level1"
                value={form.stateCode}
                onChange={(event) => change("stateCode", event.target.value)}
                options={states}
              />
            </FormField>
          </div>
          <FormField label={translate("store.address.addressLine")}>
            <TextInput
              name="addressLine"
              required
              maxLength={300}
              autoComplete="street-address"
              value={form.addressLine}
              onChange={(event) => change("addressLine", event.target.value)}
            />
          </FormField>
          <FormField label={translate("store.address.deliveryInstructions")} hint={translate("store.address.instructionsHint")}>
            <TextArea
              name="deliveryInstructions"
              maxLength={500}
              value={form.deliveryInstructions || ""}
              onChange={(event) => change("deliveryInstructions", event.target.value)}
            />
          </FormField>
          <Checkbox
            label={translate("store.address.makeDefault")}
            checked={form.isDefault}
            onChange={(event) => change("isDefault", event.target.checked)}
          />
        </fieldset>
        {address && <Alert type="info">{translate("store.address.retained")}</Alert>}
        <div className="modal__actions">
          <Button variant="secondary" disabled={action.busy} onClick={onClose}>{translate("common.cancel")}</Button>
          <Button type="submit" loading={action.busy}>{translate(address ? "store.address.save" : "store.address.add")}</Button>
        </div>
      </ValidatedForm>
    </Modal>
  );
}
