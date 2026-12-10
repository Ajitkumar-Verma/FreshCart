import { Button } from "../../../components/ui/Button";
import { FormField, TextInput } from "../../../components/ui/FormField";
import { initial } from ".././managementDefaults";
export function VariantEditorForm({
  saveVariant,
  setVariant,
  setVariantId,
  variant,
  variantId,
}) {
  return (
    <form className="form-grid" onSubmit={saveVariant}>
      {["SKU", "unitName", "unitQuantity", "unitPrice", "currencyCode"].map(
        (key) => (
          <FormField key={key} label={key}>
            <TextInput
              required
              value={variant[key]}
              type={
                ["unitQuantity", "unitPrice"].includes(key) ? "number" : "text"
              }
              step="any"
              onChange={(e) =>
                setVariant({
                  ...variant,
                  [key]: e.target.value,
                })
              }
            />
          </FormField>
        ),
      )}
      <label className="check-row">
        <input
          type="checkbox"
          checked={variant.isDefault}
          onChange={(e) =>
            setVariant({
              ...variant,
              isDefault: e.target.checked,
            })
          }
        />
        Default variant
      </label>
      <label className="check-row">
        <input
          type="checkbox"
          checked={variant.isActive}
          onChange={(event) =>
            setVariant({
              ...variant,
              isActive: event.target.checked,
            })
          }
        />
        Active variant
      </label>
      <Button type="submit">
        {variantId ? "Save variant" : "Add variant"}
      </Button>
      {variantId && (
        <button
          type="button"
          className="text-button"
          onClick={() => {
            setVariant(initial.variant);
            setVariantId("");
          }}
        >
          Cancel
        </button>
      )}
    </form>
  );
}
