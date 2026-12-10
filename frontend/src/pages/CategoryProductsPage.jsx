import { Pagination } from "../components/ui/Pagination";
import { allApi } from "../apis/allApi";
import { useEffect, useState } from "react";
import { freshcartApi } from "../apis/freshcartApi";
import { ProductCard } from "../components/catalog/ProductCard";
import { Button } from "../components/ui/Button";
import { Alert } from "../components/ui/Alert";
import { customerApi } from "../apis/customerApi";

export function CategoryProductsPage({ categoryId, onNavigate, onBuyNow }) {
  const [page, setPage] = useState(1),
    [hasMore, setHasMore] = useState(false),
    [revision, setRevision] = useState(0);
  const [category, setCategory] = useState(null);
  const [products, setProducts] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const [addingId, setAddingId] = useState("");

  const addToCart = async (product) => {
    setError("");
    setAddingId(product.productVariantId);
    try {
      await customerApi.addCartItem(product.productVariantId, { quantity: 1 });
    } catch (exception) {
      setError(exception.message);
    } finally {
      setAddingId("");
    }
  };

  useEffect(() => {
    let active = true;
    setLoading(true);
    Promise.all([
      freshcartApi.listCategories(),
      allApi.browse.products({ categoryId, page, pageSize: 8 }),
    ])
      .then(([categoryResult, productResult]) => {
        if (!active) return;
        setCategory(
          (categoryResult.data || []).find((item) => item.id === categoryId) ||
            null,
        );
        setProducts(productResult.data.items);
        setHasMore(productResult.data.hasMore);
        setError("");
      })
      .catch((exception) => {
        if (active) setError(exception.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });
    return () => {
      active = false;
    };
  }, [categoryId, page, revision]);

  return (
    <section className="section catalog-page">
      <button
        className="text-button category-back"
        onClick={() => onNavigate("products")}
      >
        ← All products
      </button>
      <p className="eyebrow">FRESH BY CATEGORY</p>
      <h1>{category?.name || "Category"}</h1>
      <p className="muted">
        Browse products in this category from local shops.
      </p>
      {error && (
        <Alert type="error">
          {error}
          <button
            className="text-button"
            onClick={() => setRevision((v) => v + 1)}
          >
            Try again
          </button>
        </Alert>
      )}
      {loading && <p className="muted">Loading products…</p>}
      {!loading && !error && products.length > 0 && (
        <div className="product-grid">
          {products.map((product) => (
            <ProductCard
              key={product.productVariantId || product.id}
              product={product}
              onAdd={addToCart}
              onBuyNow={() => onBuyNow(product.productVariantId, 1)}
              onView={() => onNavigate("product:" + product.productId)}
              isAdding={addingId === product.productVariantId}
            />
          ))}
        </div>
      )}
      {!loading && !error && products.length === 0 && (
        <div className="empty-state">
          <p>No products are listed in this category yet.</p>
          <Button onClick={() => onNavigate("products")}>
            Browse all products
          </Button>
        </div>
      )}
      <Pagination
        page={page}
        hasMore={hasMore}
        loading={loading}
        onChange={setPage}
      />
    </section>
  );
}
