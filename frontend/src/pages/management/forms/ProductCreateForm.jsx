import { ValidatedForm } from "../../../components/ui/ValidatedForm";
import { translate } from "../../../translations";
import { Button } from "../../../components/ui/Button";
import {
  FormField,
  Select,
  TextArea,
  TextInput,
} from "../../../components/ui/FormField";
export function ProductCreateForm({
  categories,
  createProduct,
  form,
  setForm,
  shops,
  errors,
}) {
  return (
    <ValidatedForm className="form-card" onSubmit={createProduct} errors={errors}>
      <h3>{translate("product.new")}</h3>
      <FormField name="shopId" label={translate("product.shop")}>
        <Select
          required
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
        />
      </FormField>
      <FormField
        name="categoryId" label={translate("product.category")}
        hint={
          categories.length
            ? translate("product.categoryHint")
            : translate("product.noCategories")
        }
      >
        <Select
          required
          disabled={!categories.length}
          value={form.categoryId}
          onChange={(e) =>
            setForm({
              ...form,
              categoryId: e.target.value,
            })
          }
          options={categories.map((c) => ({
            value: c.id || c.categoryId,
            label: c.name,
          }))}
          placeholder={
            categories.length ? translate("product.chooseCategory") : translate("product.noCategoriesShort")
          }
        />
      </FormField>
      {[
        "name",
        "sku",
        "unitName",
        "unitQuantity",
        "unitPrice",
        "currencyCode",
      ].map((key) => (
        <FormField key={key} name={key} label={translate("product." + key)}>
          <TextInput
            required
            value={form[key]}
            type={
              ["unitQuantity", "unitPrice"].includes(key) ? "number" : "text"
            }
            step={key === "unitPrice" ? "0.01" : "any"}
            onChange={(e) =>
              setForm({
                ...form,
                [key]: e.target.value,
              })
            }
          />
        </FormField>
      ))}
      <FormField name="description" label={translate("product.description")}>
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
      <h4>{translate("product.sourcing")}</h4>
      <FormField name="origin" label={translate("product.origin")}>
        <TextInput
          maxLength={120}
          value={form.origin || ""}
          onChange={(e) => setForm({ ...form, origin: e.target.value })}
          placeholder={translate("product.originExample")}
        />
      </FormField>
      <FormField name="season" label={translate("product.season")}>
        <TextInput
          maxLength={80}
          value={form.season || ""}
          onChange={(e) => setForm({ ...form, season: e.target.value })}
          placeholder={translate("product.seasonExample")}
        />
      </FormField>
      <FormField name="grade" label={translate("product.grade")}>
        <TextInput
          maxLength={80}
          value={form.grade || ""}
          onChange={(e) => setForm({ ...form, grade: e.target.value })}
          placeholder={translate("product.gradeExample")}
        />
      </FormField>
      <FormField name="packedOn" label={translate("product.packedOn")}>
        <TextInput
          type="date"
          max={new Date().toISOString().slice(0, 10)}
          value={form.packedOn || ""}
          onChange={(e) => setForm({ ...form, packedOn: e.target.value })}
        />
      </FormField>
      <FormField name="storageInstructions" label={translate("product.storage")}>
        <TextArea
          maxLength={500}
          value={form.storageInstructions || ""}
          onChange={(e) =>
            setForm({ ...form, storageInstructions: e.target.value })
          }
          placeholder={translate("product.storageExample")}
        />
      </FormField>
      <FormField name="certificationName" label={translate("product.certification")}>
        <TextInput
          maxLength={120}
          value={form.certificationName || ""}
          onChange={(e) =>
            setForm({ ...form, certificationName: e.target.value })
          }
          placeholder={translate("product.optional")}
        />
      </FormField>
      <FormField name="certificationReference" label={translate("product.certificationReference")}>
        <TextInput
          maxLength={160}
          value={form.certificationReference || ""}
          onChange={(e) =>
            setForm({ ...form, certificationReference: e.target.value })
          }
        />
      </FormField>
      <p className="muted">{translate("product.certificationNote")}</p>
      <Button type="submit" disabled={!categories.length}>
        Create product
      </Button>
    </ValidatedForm>
  );
}
