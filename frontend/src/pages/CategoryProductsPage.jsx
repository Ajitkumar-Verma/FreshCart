import { useEffect, useState } from "react";
import { freshcartApi } from "../apis/freshcartApi";
import { ProductCard } from "../components/catalog/ProductCard";
import { Button } from "../components/ui/Button";
import { Alert } from "../components/ui/Alert";

export function CategoryProductsPage({ categoryId, onAddToCart, onNavigate }) {
  const [category, setCategory] = useState(null);
  const [products, setProducts] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    setLoading(true);
    Promise.all([freshcartApi.listCategories(), freshcartApi.listProducts({ categoryId })])
      .then(([categoryResult, productResult]) => {
        if (!active) return;
        setCategory((categoryResult.data || []).find((item) => item.id === categoryId) || null);
        setProducts(productResult.data || []);
        setError("");
      })
      .catch((exception) => { if (active) setError(exception.message); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, [categoryId]);

  return <section className="section">
    <button className="text-button category-back" onClick={() => onNavigate("products")}>← All products</button>
    <p className="eyebrow">FRESH BY CATEGORY</p>
    <h1>{category?.name || "Category"}</h1>
    <p className="muted">Browse products in this category from local shops.</p>
    {error && <Alert type="error">{error}</Alert>}
    {loading && <p className="muted">Loading products…</p>}
    {!loading && !error && products.length > 0 && <div className="product-grid">{products.map((product) => <ProductCard key={product.productVariantId || product.id} product={product} onAdd={onAddToCart} />)}</div>}
    {!loading && !error && products.length === 0 && <div className="empty-state"><p>No products are listed in this category yet.</p><Button onClick={() => onNavigate("products")}>Browse all products</Button></div>}
  </section>;
}
