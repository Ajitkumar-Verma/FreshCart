import { Pagination } from "../components/ui/Pagination";
import { allApi } from "../apis/allApi";
import { useEffect, useState } from "react";
import { freshcartApi } from "../apis/freshcartApi";
import { FilterBar } from "../components/catalog/FilterBar";
import { ProductCard } from "../components/catalog/ProductCard";
import { Alert } from "../components/ui/Alert";
import { customerApi } from "../apis/customerApi";

export function ProductsPage({ onNavigate, onBuyNow, initialSearch = "" }) {
  const [page, setPage] = useState(1), [hasMore, setHasMore] = useState(false), [loading, setLoading] = useState(true), [revision, setRevision] = useState(0);
  const [products, setProducts] = useState([]);
  const [categories, setCategories] = useState([]);
  const [filters, setFilters] = useState({ search: initialSearch, categoryId: "", minimumPrice: "", maximumPrice: "", availableOnly: false });
  const [error, setError] = useState("");
  const [cartMessage, setCartMessage] = useState("");
  const [addingId, setAddingId] = useState("");
  const addToCart = async (product) => {
    setError("");
    setCartMessage("");
    setAddingId(product.productVariantId);
    try {
      await customerApi.addCartItem(product.productVariantId, { quantity: 1 });
      setCartMessage(product.name + " added to your draft cart.");
    } catch (exception) {
      setError(exception.message);
    } finally {
      setAddingId("");
    }
  };
  useEffect(() => { freshcartApi.listCategories().then((result) => setCategories(result.data || [])).catch(() => {}); }, []);
  useEffect(() => {
    let active = true; setLoading(true); setError("");
    const timer = setTimeout(() => {
      allApi.browse.products({ ...filters, search: undefined, query: filters.search, page }).then((result) => { if (active) { setProducts(result.data.items); setHasMore(result.data.hasMore); } }).catch((exception) => { if (active) setError(exception.message); }).finally(() => { if (active) setLoading(false); });
    }, 250);
    return () => { active = false; clearTimeout(timer); };
  }, [filters, page, revision]);
  return <section className="section">
    <div className="section-heading"><div><p className="eyebrow">THE MARKET</p><h1>Fresh for today.</h1><p className="muted">Browse produce from trusted local shops.</p></div></div>
    {categories.length > 0 && <div className="category-links-section"><div className="panel-heading"><h2>Shop by category</h2></div><div className="category-links">{categories.map((category) => <button key={category.id} className="category-link-card" onClick={() => onNavigate(`category:${category.id}`)}><span className="category-link-card__icon">{category.name.toLowerCase().includes("fruit") ? "🍎" : category.name.toLowerCase().includes("veget") ? "🥬" : category.name.toLowerCase().includes("bak") ? "🥖" : category.name.toLowerCase().includes("dairy") ? "🥛" : category.name.toLowerCase().includes("beverage") ? "🧃" : "🛒"}</span><strong>{category.name}</strong><span>Browse items →</span></button>)}</div></div>}
    <FilterBar filters={filters} categories={categories} onChange={(change) => { setFilters((current) => ({ ...current, ...change })); setPage(1); }} />
    {loading && <p role="status">Loading products…</p>}{error && <Alert type="error">{error} <button className="text-button" onClick={() => setRevision((value) => value + 1)}>Try again</button></Alert>}
    {cartMessage && <p className="success-text" role="status">{cartMessage}</p>}
    <div className="product-grid" aria-busy={loading}>{products.map((product) => <ProductCard key={product.productVariantId || product.id} product={product} onAdd={addToCart} onBuyNow={() => onBuyNow(product.productVariantId, 1)} onView={() => onNavigate("product:" + product.productId)} isAdding={addingId === product.productVariantId} />)}</div>
    {!loading && !products.length && !error && <div className="empty-state">No produce matched those filters.</div>}
    <Pagination page={page} hasMore={hasMore} loading={loading} onChange={setPage} />
  </section>;
}
