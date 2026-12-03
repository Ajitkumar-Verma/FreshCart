import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { customerApi } from "../apis/customerApi";
import { Button } from "../components/ui/Button";
import { FormField, Select, TextInput } from "../components/ui/FormField";
import { routes } from "../constants/routes";
import { money } from "../utils/format";

export function WishlistsPage({ onNavigate }) {
  const [lists, setLists] = useState([]);
  const [selected, setSelected] = useState("");
  const [items, setItems] = useState([]);
  const [products, setProducts] = useState([]);
  const [name, setName] = useState("");
  const [renamed, setRenamed] = useState("");
  const [productId, setProductId] = useState("");
  const [busy, setBusy] = useState(false);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const loadLists = async () => {
    const result = await allApi.wishlists.list();
    const next = result.data || [];
    setLists(next);
    setSelected((current) => next.some((item) => item.id === current) ? current : next[0]?.id || "");
    return next;
  };
  const loadItems = async () => { if (selected) setItems((await allApi.wishlists.items(selected)).data || []); };
  useEffect(() => {
    Promise.all([loadLists(), allApi.products.list().then((result) => setProducts([...new Map((result.data || []).map((product) => [product.productId, product])).values()]))])
      .catch((exception) => setError(exception.message)).finally(() => setLoading(false));
  }, []);
  useEffect(() => {
    let active = true;
    setItems([]);
    setRenamed(lists.find((item) => item.id === selected)?.name || "");
    if (selected) allApi.wishlists.items(selected).then((result) => { if (active) setItems(result.data || []); }).catch((exception) => { if (active) setError(exception.message); });
    return () => { active = false; };
  }, [selected]);
  const act = async (operation, success) => {
    setBusy(true); setError(""); setMessage("");
    try { await operation(); setMessage(success); }
    catch (exception) { setError(exception.message); }
    finally { setBusy(false); }
  };
  return <section className="section narrow"><p className="eyebrow">SAVE FOR LATER</p><h1>Your wishlists.</h1>
    {error && <p className="field__error" role="alert">{error}</p>}{message && <p role="status">{message}</p>}
    <form className="form-card" onSubmit={(event) => { event.preventDefault(); act(async () => { const result = await allApi.wishlists.create({ name: name.trim() }); await loadLists(); setSelected(result.data.id); setRenamed(result.data.name); setName(""); }, "Wishlist created."); }}><FormField label="New wishlist"><TextInput required maxLength={100} value={name} onChange={(event) => setName(event.target.value)} placeholder="Weekly groceries" /></FormField><Button disabled={busy || !name.trim()} type="submit">Create wishlist</Button></form>
    {loading && <p role="status">Loading wishlists…</p>}
    {lists.length > 0 ? <div className="management-panel"><FormField label="Choose wishlist"><Select value={selected} onChange={(event) => setSelected(event.target.value)} options={lists.map((item) => ({ value: item.id, label: item.name }))} /></FormField>
      {selected && <><form className="form-grid" onSubmit={(event) => { event.preventDefault(); act(async () => { await allApi.wishlists.rename(selected, { name: renamed.trim() }); await loadLists(); }, "Wishlist renamed."); }}><FormField label="Wishlist name"><TextInput required maxLength={100} value={renamed} onChange={(event) => setRenamed(event.target.value)} /></FormField><div className="workflow-actions"><Button type="submit" variant="secondary" disabled={busy || !renamed.trim()}>Rename</Button><button type="button" className="text-button danger-text" disabled={busy} onClick={() => { if (window.confirm("Delete this wishlist?")) act(async () => { await allApi.wishlists.remove(selected); await loadLists(); }, "Wishlist deleted."); }}>Delete list</button></div></form>
        <form className="form-grid" onSubmit={(event) => { event.preventDefault(); act(async () => { await allApi.wishlists.add(selected, productId); await loadItems(); setProductId(""); }, "Product saved."); }}><FormField label="Save a product"><Select required value={productId} onChange={(event) => setProductId(event.target.value)} options={products.map((product) => ({ value: product.productId, label: product.name }))} /></FormField><Button type="submit" disabled={busy || !productId}>Save product</Button></form>
        {items.map((item) => <article className="user-row" key={item.id}><div><strong>{item.productName}</strong><small>{money(item.price, item.currencyCode)}</small></div><div className="workflow-actions"><button className="text-button" onClick={() => onNavigate(routes.productPagePrefix + item.productId)}>View product</button><Button variant="secondary" disabled={busy} onClick={() => act(async () => { const result = await allApi.products.get(item.productId); await customerApi.addCartItem(result.data.productVariantId, { quantity: 1 }); }, "Product added to your cart.")}>Add to cart</Button><button className="text-button danger-text" disabled={busy} onClick={() => act(async () => { await allApi.wishlists.removeItem(selected, item.productId); await loadItems(); }, "Product removed.")}>Remove</button></div></article>)}
        {!items.length && <p className="muted">No saved products in this wishlist.</p>}</>}
    </div> : !loading && <p className="empty-state">Create a wishlist to save your favourite products.</p>}
  </section>;
}
