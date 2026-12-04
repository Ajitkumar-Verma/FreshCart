import { useEffect, useState } from "react";
import { allApi } from "../apis/allApi";
import { customerApi } from "../apis/customerApi";
import { DataGrid } from "../components/ui/DataGrid";
import { ConfirmDialog } from "../components/ui/ConfirmDialog";
import { routes } from "../constants/routes";
import { money } from "../utils/format";
import { toast } from "../features/toast";
export function WishlistDetailsPage({ wishlistId, onNavigate }) {
  const [list, setList] = useState(null), [items, setItems] = useState([]), [loading, setLoading] = useState(true), [removing, setRemoving] = useState(null), [busy, setBusy] = useState(false);
  const load = async () => { try { const [lists, products] = await Promise.all([allApi.wishlists.list(), allApi.wishlists.items(wishlistId)]); setList(lists.data.find((item) => item.id === wishlistId) || null); setItems(products.data || []); } catch { /* The shared toast reports failures. */ } finally { setLoading(false); } };
  useEffect(() => { load(); }, [wishlistId]);
  return <section className="section"><button className="text-button" onClick={() => onNavigate(routes.wishlists)}>All wishlists</button><div className="section-heading"><h1>{list?.name || "Wishlist"}</h1>{list && <button className="button button--secondary" onClick={() => onNavigate(routes.wishlistEditPrefix + wishlistId)}>Edit wishlist name</button>}</div>{!loading && !list ? <p>This wishlist is unavailable.</p> : <div className="management-panel"><DataGrid title="Saved products" items={items} loading={loading} columns={[{ key: "name", label: "Product", value: (item) => item.productName }, { key: "price", label: "Price", value: (item) => money(item.price, item.currencyCode) }]} toolbarActions={<button className="button button--primary" disabled={!list} onClick={() => onNavigate(routes.wishlistAddPrefix + wishlistId)}>+ Add product</button>} onRowClick={(item) => onNavigate(routes.productPagePrefix + item.productId)} actions={(item) => [{ label: "View product", onClick: () => onNavigate(routes.productPagePrefix + item.productId) }, { label: "Add to cart", disabled: busy, onClick: async () => { setBusy(true); try { const { data } = await allApi.products.get(item.productId); await customerApi.addCartItem(data.productVariantId, { quantity: 1 }); toast.success("Product added to cart."); } catch {} finally { setBusy(false); } } }, { label: "Remove", danger: true, onClick: () => setRemoving(item) }]} /></div>}{removing && <ConfirmDialog title={"Remove " + removing.productName + "?"} onClose={() => setRemoving(null)} onConfirm={async () => { await allApi.wishlists.removeItem(wishlistId, removing.productId); await load(); toast.success("Product removed from wishlist."); }} />}</section>;
}
