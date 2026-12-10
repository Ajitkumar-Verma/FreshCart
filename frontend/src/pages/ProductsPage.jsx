import { Pagination } from "../components/ui/Pagination";
import { allApi } from "../apis/allApi";
import { useEffect, useState } from "react";
import { freshcartApi } from "../apis/freshcartApi";
import { FilterBar } from "../components/catalog/FilterBar";
import { ProductCard } from "../components/catalog/ProductCard";
import { Alert } from "../components/ui/Alert";
import { customerApi } from "../apis/customerApi";

export function ProductsPage({
  onNavigate,
  onBuyNow,
  initialSearch = "",
  searchTerm = initialSearch,
  onSearchChange = () => {},
  initialShopId = "",
  initialShopName = "",
}) {
  const [page, setPage] = useState(1),
    [hasMore, setHasMore] = useState(false),
    [loading, setLoading] = useState(true),
    [revision, setRevision] = useState(0);
  const [products, setProducts] = useState([]);
  const [categories, setCategories] = useState([]);
  const [filters, setFilters] = useState({
    categoryId: "",
    minimumPrice: "",
    maximumPrice: "",
    availableOnly: false,
    shopId: initialShopId,
  });
  const activeFilters = { ...filters, search: searchTerm };
  const [error, setError] = useState("");
  const [addingId, setAddingId] = useState("");
  const updateFilters = (change) => {
    const { search, ...otherFilters } = change;
    if (typeof search === "string") onSearchChange(search);
    if (Object.keys(otherFilters).length)
      setFilters((current) => ({ ...current, ...otherFilters }));
    setPage(1);
  };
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
    freshcartApi
      .listCategories()
      .then((result) => setCategories(result.data || []))
      .catch(() => {});
  }, []);
  useEffect(() => {
    let active = true;
    setLoading(true);
    setError("");
    const timer = setTimeout(() => {
      allApi.browse
        .products({
          ...activeFilters,
          search: undefined,
          query: searchTerm,
          pageSize: 8,
          page,
        })
        .then((result) => {
          if (active) {
            setProducts(result.data.items);
            setHasMore(result.data.hasMore);
          }
        })
        .catch((exception) => {
          if (active) setError(exception.message);
        })
        .finally(() => {
          if (active) setLoading(false);
        });
    }, 250);
    return () => {
      active = false;
      clearTimeout(timer);
    };
  }, [filters, searchTerm, page, revision]);
  return (
    <section className="section catalog-page">
      <div className="section-heading">
        <div>
          <p className="eyebrow">
            {initialShopName ? "LOCAL SHOP" : "THE MARKET"}
          </p>
          <h1>
            {initialShopName
              ? `Fresh at ${initialShopName}.`
              : "Fresh for today."}
          </h1>
          <p className="muted">Browse produce from trusted local shops.</p>
        </div>
      </div>
      <FilterBar
        filters={activeFilters}
        categories={categories}
        onChange={updateFilters}
      />
      {loading && <p role="status">Loading products…</p>}
      {error && (
        <Alert type="error">
          {error}{" "}
          <button
            className="text-button"
            onClick={() => setRevision((value) => value + 1)}
          >
            Try again
          </button>
        </Alert>
      )}
      <div className="product-grid" aria-busy={loading}>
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
      {!loading && !products.length && !error && (
        <div className="empty-state">No produce matched those filters.</div>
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
