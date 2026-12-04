import { Button } from "../../../components/ui/Button";
import { FormField, Select, TextArea, TextInput } from "../../../components/ui/FormField";
export function ProductCreateForm({
  categories,
  createProduct,
  form,
  setForm,
  shops
}) {
  return <form className="form-card" onSubmit={createProduct}><h3>New product</h3><FormField label="Shop"><Select required value={form.shopId} onChange={e => setForm({
        ...form,
        shopId: e.target.value
      })} options={shops.map(s => ({
        value: s.id,
        label: s.name
      }))} /></FormField><FormField label="Category" hint={categories.length ? "Categories group similar products, such as Fruits or Vegetables." : "No categories are available yet. A platform admin can add one from the Categories tab."}><Select required disabled={!categories.length} value={form.categoryId} onChange={e => setForm({
        ...form,
        categoryId: e.target.value
      })} options={categories.map(c => ({
        value: c.id || c.categoryId,
        label: c.name
      }))} placeholder={categories.length ? "Choose a category" : "No categories available"} /></FormField>{["name", "sku", "unitName", "unitQuantity", "unitPrice", "currencyCode"].map(key => <FormField key={key} label={key}><TextInput required value={form[key]} type={["unitQuantity", "unitPrice"].includes(key) ? "number" : "text"} step={key === "unitPrice" ? "0.01" : "any"} onChange={e => setForm({
        ...form,
        [key]: e.target.value
      })} /></FormField>)}<FormField label="Description"><TextArea value={form.description} onChange={e => setForm({
        ...form,
        description: e.target.value
      })} /></FormField><Button type="submit" disabled={!categories.length}>Create product</Button></form>;
}
