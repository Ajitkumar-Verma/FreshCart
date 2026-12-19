import { useState } from "react";
import { allApi } from "../api/allApi";
import { Checkbox, FormField, Select, TextInput } from "../components/FormField";
import { FormActions } from "../components/operations/FormActions";
import { ValidatedForm } from "../components/ValidatedForm";
import { useFormAction } from "../hooks/useFormAction";
import { useFormValues } from "../hooks/useFormValues";
import { translate } from "../translations";

const makeSlug = (value) =>
  value
    .trim()
    .toLowerCase()
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .replace(/[^a-z0-9]+/g, "-")
    .replace(/^-|-$/g, "");

export function CategoryForm({ categories, item, onSaved, onCancel }) {
  const action = useFormAction();
  const [slugEdited, setSlugEdited] = useState(Boolean(item));
  const { values, set, bind, bindCheck } = useFormValues({
    name: item?.name || "",
    slug: item?.slug || "",
    parentCategoryId: item?.parentCategoryId || "",
    sortOrder: item?.sortOrder ?? 0,
    isActive: item?.isActive ?? true,
  });
  const save = async () => {
    const body = {
      name: values.name.trim(),
      slug: (values.slug || makeSlug(values.name)).trim().toLowerCase(),
      parentCategoryId: values.parentCategoryId || null,
      sortOrder: Number(values.sortOrder),
      isActive: Boolean(values.isActive),
    };
    const ok = await action.run(
      () => (item ? allApi.categories.update(item.id, body) : allApi.categories.create(body)),
      translate(item ? "mgmt.categories.updated" : "mgmt.categories.created"),
    );
    if (ok) onSaved();
  };
  return (
    <ValidatedForm className="form-card" errors={action.fieldErrors} onSubmit={save}>
      <fieldset className="dialog-fieldset" disabled={action.busy}>
        <FormField label={translate("mgmt.categories.name")}>
          <TextInput
            required
            maxLength={100}
            placeholder={translate("mgmt.categories.nameExample")}
            {...bind("name")}
            onChange={(event) => {
              set("name", event.target.value);
              if (!slugEdited) set("slug", makeSlug(event.target.value));
            }}
          />
        </FormField>
        <FormField label={translate("mgmt.categories.slug")} hint={translate("mgmt.categories.slugHint")}>
          <TextInput
            required
            maxLength={120}
            pattern="[a-z0-9]+(?:-[a-z0-9]+)*"
            {...bind("slug")}
            onChange={(event) => {
              setSlugEdited(true);
              set("slug", event.target.value.toLowerCase().replace(/\s+/g, "-"));
            }}
          />
        </FormField>
        <FormField label={translate("mgmt.categories.parent")}>
          <Select
            {...bind("parentCategoryId")}
            options={categories
              .filter((category) => category.id !== item?.id && !category.isDeleted)
              .map((category) => ({ value: category.id, label: category.name }))}
            placeholder={translate("mgmt.categories.noParent")}
          />
        </FormField>
        <FormField label={translate("mgmt.categories.order")}>
          <TextInput required type="number" inputMode="numeric" min="0" step="1" {...bind("sortOrder")} />
        </FormField>
        <Checkbox label={translate("mgmt.status.active")} {...bindCheck("isActive")} />
      </fieldset>
      <FormActions error={action.error} busy={action.busy} onCancel={onCancel} submitLabel={translate(item ? "mgmt.common.save" : "mgmt.categories.create")} />
    </ValidatedForm>
  );
}
