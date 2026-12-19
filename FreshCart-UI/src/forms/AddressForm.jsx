import { useState } from "react";
import { allApi } from "../api/allApi";
import { Checkbox, FormField, Select, TextArea, TextInput } from "../components/FormField";
import { Modal } from "../components/Modal";
import { ModalFormActions } from "../components/ModalFormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { gstStates } from "../config/gstStates";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { translate } from "../translations";
import { toast } from "../utils/toast";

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

const textFields = [
  ["label", "acct.address.label", 60, "off"],
  ["recipientName", "acct.address.recipient", 160, "name"],
  ["phone", "acct.address.phone", 30, "tel"],
  ["city", "acct.address.city", 100, "address-level2"],
  ["postalCode", "acct.address.postalCode", 20, "postal-code"],
];

/** Add or edit one delivery address; saves itself and calls onSaved(address) with the saved address when the API accepts it. */
export function AddressForm({ address, onSaved, onCancel }) {
  const editing = Boolean(address?.id);
  const [form, setForm] = useState(() => ({
    ...blankAddress,
    label: editing ? "" : translate("acct.address.defaultLabel"),
    ...Object.fromEntries(Object.keys(blankAddress).filter((key) => address?.[key] != null).map((key) => [key, address[key]])),
  }));
  const action = useFormSubmit();
  const change = (key, value) => setForm({ ...form, [key]: value });
  const save = () =>
    action.submit(async () => {
      const result = editing
        ? await allApi.addresses.update(address.id, form)
        : await allApi.addresses.create(form);
      toast.success(translate(editing ? "acct.address.updated" : "acct.address.added"));
      await onSaved(result?.data?.id ? result.data : address);
    });
  return (
    <ValidatedForm
      errors={action.fieldErrors}
      onSubmit={(event) => {
        event.preventDefault();
        save();
      }}
    >
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <div className="form-grid">
          {textFields.map(([key, label, maxLength, autoComplete]) => (
            <FormField key={key} label={translate(label)}>
              <TextInput
                name={key}
                type={key === "phone" ? "tel" : "text"}
                inputMode={key === "phone" ? "tel" : undefined}
                required
                maxLength={maxLength}
                autoComplete={autoComplete}
                value={form[key]}
                onChange={(event) => change(key, event.target.value)}
              />
            </FormField>
          ))}
          <FormField label={translate("acct.address.state")} hint={translate("acct.address.stateHint")}>
            <Select
              name="stateCode"
              required
              autoComplete="address-level1"
              value={form.stateCode}
              onChange={(event) => change("stateCode", event.target.value)}
              options={gstStates}
            />
          </FormField>
        </div>
        <FormField label={translate("acct.address.line")}>
          <TextInput name="addressLine" required maxLength={300} autoComplete="street-address" value={form.addressLine} onChange={(event) => change("addressLine", event.target.value)} />
        </FormField>
        <FormField label={translate("acct.address.instructions")} hint={translate("acct.address.instructionsHint")}>
          <TextArea name="deliveryInstructions" maxLength={500} value={form.deliveryInstructions || ""} onChange={(event) => change("deliveryInstructions", event.target.value)} />
        </FormField>
        <Checkbox
          label={translate("acct.address.makeDefault")}
          checked={form.isDefault}
          onChange={(event) => change("isDefault", event.target.checked)}
        />
      </fieldset>
      <ModalFormActions
        busy={action.busy}
        busyLabel={translate("acct.saving")}
        label={translate(editing ? "acct.address.save" : "acct.address.add")}
        error={action.error}
        onCancel={onCancel}
      />
    </ValidatedForm>
  );
}

/** The one address dialog, shared by the address book and checkout. It closes itself after onSaved(address) finishes. */
export function AddressDialog({ address = null, onClose, onSaved }) {
  const editing = Boolean(address?.id);
  return (
    <Modal title={translate(editing ? "acct.address.edit" : "acct.address.addNew")} onClose={onClose}>
      <AddressForm
        address={address}
        onCancel={onClose}
        onSaved={async (saved) => {
          await onSaved?.(saved);
          onClose();
        }}
      />
    </Modal>
  );
}
