import { useState } from "react";
import { FormField, TextInput } from "../components/FormField";
import { ModalFormActions } from "../components/ModalFormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormSubmit } from "../hooks/useFormSubmit";
import { translate } from "../translations";

/** Name field of a wishlist; `onSave(name)` performs the API call and may throw. */
export function WishlistNameForm({ initialName = "", onSave, onCancel, submitLabel }) {
  const [name, setName] = useState(initialName);
  const action = useFormSubmit();
  return (
    <ValidatedForm
      errors={action.fieldErrors}
      onSubmit={(event) => {
        event.preventDefault();
        action.submit(() => onSave(name.trim()));
      }}
    >
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("acct.wishlist.name")}>
          <TextInput
            name="name"
            required
            autoFocus
            maxLength={100}
            value={name}
            placeholder={translate("acct.wishlist.namePlaceholder")}
            onChange={(event) => setName(event.target.value)}
          />
        </FormField>
      </fieldset>
      <ModalFormActions busy={action.busy} busyLabel={translate("acct.saving")} label={submitLabel} error={action.error} disabled={!name.trim()} onCancel={onCancel} />
    </ValidatedForm>
  );
}
