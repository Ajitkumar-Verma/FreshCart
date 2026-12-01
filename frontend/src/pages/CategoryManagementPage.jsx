import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, Select, TextInput } from "../components/ui/FormField";

const blankCategory = { name: "", slug: "", parentCategoryId: "", sortOrder: 0, isActive: true };

const makeSlug = (value) => value.trim().toLowerCase()
  .normalize("NFD").replace(/[\u0300-\u036f]/g, "")
  .replace(/[^a-z0-9]+/g, "-").replace(/^-|-$/g, "");

export function CategoryManagementPage({ roles = [], embedded = false, onChanged }) {
  const isAdmin = roles.includes("PlatformAdmin");
  const [categories, setCategories] = useState([]);
  const [form, setForm] = useState(blankCategory);
  const [editId, setEditId] = useState("");
  const [slugWasEdited, setSlugWasEdited] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");

  const load = async () => {
    try {
      const result = await allApi.categories.manage();
      setCategories(result.data || []);
    } catch (exception) {
      setError(exception.message);
    }
  };

  useEffect(() => { if (isAdmin) load(); }, [isAdmin]);

  const reset = () => { setForm(blankCategory); setEditId(""); setSlugWasEdited(false); };
  const submit = async (event) => {
    event.preventDefault();
    setError("");
    setMessage("");
    setBusy(true);
    const body = {
      name: form.name.trim(),
      slug: (form.slug || makeSlug(form.name)).trim().toLowerCase(),
      parentCategoryId: form.parentCategoryId || null,
      sortOrder: Number(form.sortOrder),
      isActive: Boolean(form.isActive),
    };
    try {
      if (editId) await allApi.categories.update(editId, body);
      else await allApi.categories.create(body);
      await load();
      await onChanged?.();
      setMessage(editId ? "Category updated." : "Category created.");
      reset();
    } catch (exception) {
      setError(exception.message);
    } finally {
      setBusy(false);
    }
  };

  const edit = (category) => {
    setEditId(category.id);
    setForm({
      name: category.name || "",
      slug: category.slug || "",
      parentCategoryId: category.parentCategoryId || "",
      sortOrder: category.sortOrder ?? 0,
      isActive: category.isActive,
    });
    setSlugWasEdited(true);
    window.scrollTo({ top: 0, behavior: "smooth" });
  };

  const remove = async (category) => {
    if (!window.confirm(`Delete category “${category.name}”? This keeps existing product history but removes it from the category list.`)) return;
    setError("");
    setMessage("");
    try {
      await allApi.categories.remove(category.id);
      await load();
      await onChanged?.();
      setMessage("Category deleted.");
    } catch (exception) {
      setError(exception.message);
    }
  };

  const restore = async (category) => {
    setError("");
    setMessage("");
    try {
      await allApi.categories.create({
        name: category.name,
        slug: category.slug,
        parentCategoryId: category.parentCategoryId || null,
        sortOrder: category.sortOrder,
        isActive: category.isActive,
      });
      await load();
      await onChanged?.();
      setMessage("Category restored.");
    } catch (exception) {
      setError(exception.message);
    }
  };

  const toggleActivation = async (category) => {
    setError("");
    setMessage("");
    try {
      await allApi.categories.setActivation(category.id, !category.isActive);
      await load();
      await onChanged?.();
      setMessage(`Category ${category.isActive ? "deactivated" : "activated"}.`);
    } catch (exception) {
      setError(exception.message);
    }
  };

  if (!isAdmin) return <section className="section narrow"><p className="eyebrow">ADMIN ACCESS</p><h1>Categories are managed by a platform admin.</h1><p className="muted">Ask a platform admin to create or update product categories.</p></section>;

  return <section className={embedded ? "category-management-embedded" : "section"}><p className="eyebrow">CATALOG SETUP</p><h1>Categories.</h1><p className="muted">Categories group similar products, for example Fruits, Vegetables, or Dairy.</p>
    <div className="category-suggestions"><span>Quick suggestions:</span>{["Fruits", "Vegetables", "Dairy", "Bakery", "Beverages", "Snacks"].map((name) => <button key={name} type="button" onClick={() => { setForm({ ...blankCategory, name, slug: makeSlug(name), sortOrder: categories.length }); setEditId(""); setSlugWasEdited(true); }}>{name}</button>)}</div>
    <div className="workflow-grid category-page-grid">
      <form className="form-card" onSubmit={submit}>
        <h2>{editId ? "Edit category" : "Add a category"}</h2>
        <FormField label="Category name"><TextInput required maxLength={100} value={form.name} onChange={(event) => setForm((current) => ({ ...current, name: event.target.value, ...(!slugWasEdited ? { slug: makeSlug(event.target.value) } : {}) }))} placeholder="e.g. Fruits" /></FormField>
        <FormField label="URL slug" hint="Lowercase letters, numbers, and hyphens only."><TextInput required maxLength={120} pattern="[a-z0-9]+(?:-[a-z0-9]+)*" value={form.slug} onChange={(event) => { setSlugWasEdited(true); setForm((current) => ({ ...current, slug: event.target.value.toLowerCase().replace(/\s+/g, "-") })); }} placeholder="e.g. fruits" /></FormField>
        <FormField label="Parent category (optional)"><Select value={form.parentCategoryId} onChange={(event) => setForm((current) => ({ ...current, parentCategoryId: event.target.value }))} options={categories.filter((category) => category.id !== editId && !category.isDeleted).map((category) => ({ value: category.id, label: category.name }))} placeholder="No parent" /></FormField>
        <FormField label="Display order"><TextInput required type="number" min="0" step="1" value={form.sortOrder} onChange={(event) => setForm((current) => ({ ...current, sortOrder: event.target.value }))} /></FormField>
        <label className="check-row"><input type="checkbox" checked={form.isActive} onChange={(event) => setForm((current) => ({ ...current, isActive: event.target.checked }))} /> Active</label>
        <div className="workflow-actions"><Button type="submit" disabled={busy}>{busy ? "Saving…" : editId ? "Save changes" : "Create category"}</Button>{editId && <button className="text-button" type="button" onClick={reset}>Cancel</button>}</div>
      </form>
      <div className="management-panel"><h2>Product categories</h2>{categories.length === 0 && <p className="muted">No categories yet. Create the first one here.</p>}{categories.map((category) => <div className="user-row category-row" key={category.id}><div><strong>{category.name}</strong><small>{category.slug} · Order {category.sortOrder}</small></div><div className="workflow-actions"><span className={`category-status ${category.isDeleted ? "category-status--deleted" : category.isActive ? "category-status--active" : "category-status--inactive"}`}>{category.isDeleted ? "Deleted" : category.isActive ? "Active" : "Inactive"}</span>{category.isDeleted ? <button className="text-button" onClick={() => restore(category)}>Restore</button> : <><button className="text-button" onClick={() => edit(category)}>Edit</button><button className={`text-button ${category.isActive ? "danger-text" : ""}`} onClick={() => toggleActivation(category)}>{category.isActive ? "Deactivate" : "Activate"}</button><button className="text-button danger-text" onClick={() => remove(category)}>Delete</button></>}</div></div>)}</div>
    </div>
    {error && <p className="field__error" role="alert">{error}</p>}{message && <p className="success-text" role="status">{message}</p>}
  </section>;
}
