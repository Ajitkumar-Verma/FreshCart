import { useEffect, useState } from "react";
import { freshcartApi } from "../apis/freshcartApi";
import { FilterBar } from "../components/catalog/FilterBar";
import { ProductCard } from "../components/catalog/ProductCard";
import { Alert } from "../components/ui/Alert";

export function ProductsPage({ onAddToCart, onNavigate }) {
  const [products, setProducts] = useState([]);
  const [categories, setCategories] = useState([]);
  const [filters, setFilters] = useState({ search: "", categoryId: "", minimumPrice: "", maximumPrice: "", availableOnly: false });
  const [error, setError] = useState("");
  useEffect(() => { freshcartApi.listCategories().then((result) => setCategories(result.data || [])).catch(() => {}); }, []);
  useEffect(() => {
    const timer = setTimeout(() => {
      freshcartApi.listProducts(filters).then((result) => { setProducts(result.data || []); setError(""); }).catch((exception) => setError(exception.message));
    }, 250);
    return () => clearTimeout(timer);
  }, [filters]);
  return <section className="section">
    <div className="section-heading"><div><p className="eyebrow">THE MARKET</p><h1>Fresh for today.</h1><p className="muted">Browse produce from trusted local shops.</p></div></div>
    {categories.length > 0 && <div className="category-links-section"><div className="panel-heading"><h2>Shop by category</h2></div><div className="category-links">{categories.map((category) => <button key={category.id} className="category-link-card" onClick={() => onNavigate(`category:${category.id}`)}><span className="category-link-card__icon">{category.name.toLowerCase().includes("fruit") ? "🍎" : category.name.toLowerCase().includes("veget") ? "🥬" : category.name.toLowerCase().includes("bak") ? "🥖" : category.name.toLowerCase().includes("dairy") ? "🥛" : category.name.toLowerCase().includes("beverage") ? "🧃" : "🛒"}</span><strong>{category.name}</strong><span>Browse items →</span></button>)}</div></div>}
    <FilterBar filters={filters} categories={categories} onChange={(change) => setFilters((current) => ({ ...current, ...change }))} />
    {error && <Alert type="error">{error}</Alert>}
    <div className="product-grid">{products.map((product) => <ProductCard key={product.productVariantId || product.id} product={product} onAdd={onAddToCart} />)}</div>
    {!products.length && !error && <div className="empty-state">No produce matched those filters.</div>}
  </section>;
}
