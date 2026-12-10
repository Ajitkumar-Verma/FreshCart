import { adminApi } from "../../../apis/adminApi";
import { Button } from "../../../components/ui/Button";
import { FormField, TextInput } from "../../../components/ui/FormField";
export function UserEditorForm({
  action,
  editId,
  form,
  load,
  setEditId,
  setForm,
}) {
  return (
    <form
      className="form-grid"
      onSubmit={async (e) => {
        e.preventDefault();
        const ok = await action.run(
          () => adminApi.updateUser(editId, form),
          "User updated.",
        );
        if (ok) {
          setEditId("");
          load();
        }
      }}
    >
      <FormField label="Display name">
        <TextInput
          required
          value={form.displayName}
          onChange={(e) =>
            setForm({
              ...form,
              displayName: e.target.value,
            })
          }
        />
      </FormField>
      <FormField label="Email">
        <TextInput
          required
          type="email"
          value={form.email}
          onChange={(e) =>
            setForm({
              ...form,
              email: e.target.value,
            })
          }
        />
      </FormField>
      <FormField label="Phone (optional)">
        <TextInput
          type="tel"
          maxLength={30}
          value={form.phoneNumber || ""}
          onChange={(e) =>
            setForm({
              ...form,
              phoneNumber: e.target.value,
            })
          }
        />
      </FormField>
      <Button type="submit">Save user</Button>
    </form>
  );
}
