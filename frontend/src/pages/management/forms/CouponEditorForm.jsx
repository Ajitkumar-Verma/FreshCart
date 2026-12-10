import { Button } from "../../../components/ui/Button";
import { FormField, Select, TextInput } from "../../../components/ui/FormField";
export function CouponEditorForm({
  blank,
  editId,
  form,
  isAdmin,
  save,
  setEditId,
  setForm,
  shops,
}) {
  return (
    <form className="form-card" onSubmit={save}>
      <h3>{editId ? "Edit coupon" : "Create coupon"}</h3>
      <FormField label={isAdmin ? "Shop (optional)" : "Shop"}>
        <Select
          required={!isAdmin}
          value={form.shopId}
          onChange={(e) =>
            setForm({
              ...form,
              shopId: e.target.value,
            })
          }
          options={shops.map((s) => ({
            value: s.id,
            label: s.name,
          }))}
          placeholder={isAdmin ? "Platform-wide" : "Choose shop"}
        />
      </FormField>
      <FormField label="Code">
        <TextInput
          required
          maxLength={40}
          value={form.code}
          onChange={(e) =>
            setForm({
              ...form,
              code: e.target.value.toUpperCase(),
            })
          }
        />
      </FormField>
      <FormField label="Discount type">
        <Select
          value={form.discountType}
          onChange={(e) =>
            setForm({
              ...form,
              discountType: e.target.value,
            })
          }
          options={[
            {
              value: 0,
              label: "Percent",
            },
            {
              value: 1,
              label: "Fixed amount",
            },
          ]}
        />
      </FormField>
      <div className="form-grid">
        <FormField label="Discount value">
          <TextInput
            type="number"
            min=".01"
            step=".01"
            max={Number(form.discountType) === 0 ? 100 : undefined}
            required
            value={form.discountValue}
            onChange={(e) =>
              setForm({
                ...form,
                discountValue: e.target.value,
              })
            }
          />
        </FormField>
        <FormField label="Minimum order">
          <TextInput
            type="number"
            min="0"
            step=".01"
            value={form.minimumOrder}
            onChange={(e) =>
              setForm({
                ...form,
                minimumOrder: e.target.value,
              })
            }
          />
        </FormField>
        <FormField label="Starts">
          <TextInput
            required
            type="datetime-local"
            value={form.startsAt}
            onChange={(e) =>
              setForm({
                ...form,
                startsAt: e.target.value,
              })
            }
          />
        </FormField>
        <FormField label="Ends">
          <TextInput
            type="datetime-local"
            value={form.endsAt}
            onChange={(e) =>
              setForm({
                ...form,
                endsAt: e.target.value,
              })
            }
          />
        </FormField>
        <FormField label="Usage limit">
          <TextInput
            type="number"
            min="1"
            value={form.usageLimit}
            onChange={(e) =>
              setForm({
                ...form,
                usageLimit: e.target.value,
              })
            }
          />
        </FormField>
      </div>
      <label className="check-row">
        <input
          type="checkbox"
          checked={form.isActive}
          onChange={(event) =>
            setForm({
              ...form,
              isActive: event.target.checked,
            })
          }
        />
        Available for checkout
      </label>
      <Button type="submit">Save coupon</Button>
      {editId && (
        <button
          type="button"
          className="text-button"
          onClick={() => {
            setEditId("");
            setForm(blank);
          }}
        >
          Cancel
        </button>
      )}
    </form>
  );
}
