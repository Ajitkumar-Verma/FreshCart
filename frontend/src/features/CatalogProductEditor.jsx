import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { Button } from "../components/ui/Button";
import { FormField, Select, TextArea, TextInput } from "../components/ui/FormField";

export function CatalogProductEditor({ product, categories, onSaved, onDeleted }) {
  const [form, setForm] = useState({ name: "", description: "", categoryId: "", isActive: true });
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const [message, setMessage] = useState("");
  const productId = product.productId || product.id;
  useEffect(() => { setForm({ name: product.name, description: product.description || "", categoryId: product.categoryId, isActive: true }); setMessage(""); }, [productId]);
  return <div className="management-panel"><h3>Edit product details</h3><small className="break-word">Product ID: {productId}</small><form className="form-card" onSubmit={async (event) => { event.preventDefault(); setBusy(true); setError(""); setMessage(""); try { const result = await allApi.products.update(productId, form); await onSaved(result.data); setMessage("Product updated."); } catch (exception) { setError(exception.message); } finally { setBusy(false); } }}><FormField label="Product name"><TextInput required maxLength={180} value={form.name} onChange={(event) => setForm({ ...form, name: event.target.value })} /></FormField><FormField label="Category"><Select required value={form.categoryId} onChange={(event) => setForm({ ...form, categoryId: event.target.value })} options={categories.map((category) => ({ value: category.id, label: category.name }))} /></FormField><FormField label="Description"><TextArea maxLength={2000} value={form.description} onChange={(event) => setForm({ ...form, description: event.target.value })} /></FormField><label className="check-row"><input type="checkbox" checked={form.isActive} onChange={(event) => setForm({ ...form, isActive: event.target.checked })} />Make available in catalog when saving</label><div className="workflow-actions"><Button disabled={busy} type="submit">{busy ? "Saving…" : "Save product"}</Button><button type="button" className="text-button danger-text" disabled={busy} onClick={async () => { if (!window.confirm(`Delete ${product.name}?`)) return; setBusy(true); setError(""); try { await allApi.products.remove(productId); await onDeleted(); } catch (exception) { setError(exception.message); } finally { setBusy(false); } }}>Delete product</button></div></form>{error && <p className="field__error" role="alert">{error}</p>}{message && <p role="status">{message}</p>}</div>;
}
