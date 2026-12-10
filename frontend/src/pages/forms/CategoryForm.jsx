import { Button } from "../../components/ui/Button";
import { FormField, Select, TextInput } from "../../components/ui/FormField";
const blankCategory = {
  name: "",
  slug: "",
  parentCategoryId: "",
  sortOrder: 0,
  isActive: true,
};
const makeSlug = (value) =>
  value
    .trim()
    .toLowerCase()
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .replace(/[^a-z0-9]+/g, "-")
    .replace(/^-|-$/g, "");
export function CategoryForm({
  busy,
  categories,
  editId,
  form,
  reset,
  setForm,
  setSlugWasEdited,
  slugWasEdited,
  submit,
}) {
  return (
    <form className="form-card" onSubmit={submit}>
      <h2>{editId ? "Edit category" : "Add a category"}</h2>
      <FormField label="Category name">
        <TextInput
          required
          maxLength={100}
          value={form.name}
          onChange={(event) =>
            setForm((current) => ({
              ...current,
              name: event.target.value,
              ...(!slugWasEdited
                ? {
                    slug: makeSlug(event.target.value),
                  }
                : {}),
            }))
          }
          placeholder="e.g. Fruits"
        />
      </FormField>
      <FormField
        label="URL slug"
        hint="Lowercase letters, numbers, and hyphens only."
      >
        <TextInput
          required
          maxLength={120}
          pattern="[a-z0-9]+(?:-[a-z0-9]+)*"
          value={form.slug}
          onChange={(event) => {
            setSlugWasEdited(true);
            setForm((current) => ({
              ...current,
              slug: event.target.value.toLowerCase().replace(/\s+/g, "-"),
            }));
          }}
          placeholder="e.g. fruits"
        />
      </FormField>
      <FormField label="Parent category (optional)">
        <Select
          value={form.parentCategoryId}
          onChange={(event) =>
            setForm((current) => ({
              ...current,
              parentCategoryId: event.target.value,
            }))
          }
          options={categories
            .filter((category) => category.id !== editId && !category.isDeleted)
            .map((category) => ({
              value: category.id,
              label: category.name,
            }))}
          placeholder="No parent"
        />
      </FormField>
      <FormField label="Display order">
        <TextInput
          required
          type="number"
          min="0"
          step="1"
          value={form.sortOrder}
          onChange={(event) =>
            setForm((current) => ({
              ...current,
              sortOrder: event.target.value,
            }))
          }
        />
      </FormField>
      <label className="check-row">
        <input
          type="checkbox"
          checked={form.isActive}
          onChange={(event) =>
            setForm((current) => ({
              ...current,
              isActive: event.target.checked,
            }))
          }
        />{" "}
        Active
      </label>
      <div className="workflow-actions">
        <Button type="submit" disabled={busy}>
          {busy ? "Saving…" : editId ? "Save changes" : "Create category"}
        </Button>
        {editId && (
          <button className="text-button" type="button" onClick={reset}>
            Cancel
          </button>
        )}
      </div>
    </form>
  );
}
