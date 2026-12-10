import { Button } from "../../../components/ui/Button";
import {
  FormField,
  TextArea,
  TextInput,
} from "../../../components/ui/FormField";
import { initial } from ".././managementDefaults";
export function ShopEditorForm({ editId, form, saveShop, setEditId, setForm }) {
  return (
    <form className="form-card" onSubmit={saveShop}>
      <h3>{editId ? "Edit shop" : "Add a shop"}</h3>
      <FormField label="Shop name">
        <TextInput
          required
          value={form.name}
          onChange={(e) =>
            setForm({
              ...form,
              name: e.target.value,
            })
          }
        />
      </FormField>
      <FormField label="URL slug">
        <TextInput
          required
          pattern="[a-z0-9]+(?:-[a-z0-9]+)*"
          value={form.slug}
          onChange={(e) =>
            setForm({
              ...form,
              slug: e.target.value,
            })
          }
        />
      </FormField>
      <FormField label="Description">
        <TextArea
          value={form.description}
          onChange={(e) =>
            setForm({
              ...form,
              description: e.target.value,
            })
          }
        />
      </FormField>
      <Button type="submit">{editId ? "Save shop" : "Create shop"}</Button>
      {editId && (
        <button
          className="text-button"
          type="button"
          onClick={() => {
            setEditId("");
            setForm(initial.shop);
          }}
        >
          Cancel edit
        </button>
      )}
    </form>
  );
}
