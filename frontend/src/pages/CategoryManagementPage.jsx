import { CategoryForm } from "./forms/CategoryForm";
import { EntityRows } from "../components/ui/EntityRows";
import { FormDialog } from "../components/ui/FormDialog";
import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, Select, TextInput } from "../components/ui/FormField";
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
export function CategoryManagementPage({
  roles = [],
  embedded = false,
  onChanged,
}) {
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
  useEffect(() => {
    if (isAdmin) load();
  }, [isAdmin]);
  const reset = () => {
    setForm(blankCategory);
    setEditId("");
    setSlugWasEdited(false);
  };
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
    window.scrollTo({
      top: 0,
      behavior: "smooth",
    });
  };
  const remove = async (category) => {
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
      await allApi.categories.restore(category.id);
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
      setMessage(
        `Category ${category.isActive ? "deactivated" : "activated"}.`,
      );
    } catch (exception) {
      setError(exception.message);
    }
  };
  if (!isAdmin)
    return (
      <section className="section narrow">
        <p className="eyebrow">ADMIN ACCESS</p>
        <h1>Categories are managed by a platform admin.</h1>
        <p className="muted">
          Ask a platform admin to create or update product categories.
        </p>
      </section>
    );
  return (
    <section className={embedded ? "category-management-embedded" : "section"}>
      <p className="eyebrow">CATALOG SETUP</p>
      <h1>Categories.</h1>
      <p className="muted">
        Categories group similar products, for example Fruits, Vegetables, or
        Dairy.
      </p>
      <div className="workflow-grid category-page-grid">
        <EntityRows
          title="Product categories"
          items={categories}
          label={(category) => category.name}
          detail={(category) => category.slug}
          columns={[
            {
              key: "name",
              label: "Category",
              value: (category) => category.name,
            },
            {
              key: "slug",
              label: "URL slug",
              value: (category) => category.slug,
            },
            {
              key: "order",
              label: "Display order",
              value: (category) => category.sortOrder,
            },
            {
              key: "status",
              label: "Status",
              value: (category) =>
                category.isDeleted
                  ? "Deleted"
                  : category.isActive
                    ? "Active"
                    : "Inactive",
            },
          ]}
          onEdit={(category) => {
            if (!category.isDeleted) edit(category);
          }}
          onDelete={(category) => {
            if (!category.isDeleted) return remove(category);
          }}
          extra={(category) =>
            category.isDeleted ? (
              <button className="button" onClick={() => restore(category)}>
                Restore
              </button>
            ) : (
              <button
                className="button"
                onClick={() => toggleActivation(category)}
              >
                {category.isActive ? "Deactivate" : "Activate"}
              </button>
            )
          }
          toolbarActions={
            <FormDialog
              title="Category"
              editKey={editId}
              revision={message}
              busy={busy}
              onClose={reset}
            >
              <CategoryForm
                busy={busy}
                categories={categories}
                editId={editId}
                form={form}
                reset={reset}
                setForm={setForm}
                setSlugWasEdited={setSlugWasEdited}
                slugWasEdited={slugWasEdited}
                submit={submit}
              />
            </FormDialog>
          }
        />
      </div>
      {error && (
        <p className="field__error" role="alert">
          {error}
        </p>
      )}
      {message && (
        <p className="success-text" role="status">
          {message}
        </p>
      )}
    </section>
  );
}
