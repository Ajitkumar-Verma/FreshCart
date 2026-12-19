import { useState } from "react";
import { customerApi } from "../apis/customerApi";
import { FilterBar } from "../components/catalog/FilterBar";
import { ProductCard } from "../components/catalog/ProductCard";
import { Alert } from "../components/ui/Alert";
import { Pagination } from "../components/ui/Pagination";
import { apiRoutes } from "../constants/api";
import { routes } from "../constants/routes";
import { usePagedResource } from "../hooks/usePagedResource";
import { useResource } from "../hooks/useResource";
import { translate } from "../translations";

export function ProductsPage({
  onNavigate,
  onBuyNow,
  initialSearch = "",
  searchTerm = initialSearch,
  onSearchChange = () => {},
  initialShopId = "",
  initialShopName = "",
}) {
  const [page, setPage] = useState(1);
  const [filters, setFilters] = useState({
    categoryId: "",
    minimumPrice: "",
    maximumPrice: "",
    availableOnly: false,
    shopId: initialShopId,
  });
  const [actionError, setActionError] = useState("");
  const [addingId, setAddingId] = useState("");
  const categories = useResource(apiRoutes.categories, { errorPage: false });
  const query = { ...filters, query: searchTerm, pageSize: 8, page };
  const products = usePagedResource(apiRoutes.productsPage, query, { delay: 250 });
  const items = products.data?.items || [];

  const updateFilters = (change) => {
    const { search, ...otherFilters } = change;
    if (typeof search === "string") onSearchChange(search);
    setFilters((current) => ({ ...current, ...otherFilters }));
    setPage(1);
  };

  const addToCart = async (product) => {
    setActionError("");
    setAddingId(product.productVariantId);

    try {
      await customerApi.addCartItem(product.productVariantId, { quantity: 1 });
    } catch (exception) {
      setActionError(exception.message);
    } finally {
      setAddingId("");
    }
  };

  return (
    <section className="section catalog-page">
      <div className="section-heading">
        <div>
          <p className="eyebrow">{translate(initialShopName ? "catalog.localShop" : "catalog.market")}</p>
          <h1>{initialShopName ? translate("catalog.shopTitle", { name: initialShopName }) : translate("catalog.title")}</h1>
          <p className="muted">{translate("catalog.description")}</p>
        </div>
      </div>
      <FilterBar
        filters={{ ...filters, search: searchTerm }}
        categories={categories.data || []}
        onChange={updateFilters}
      />
      {products.loading && <p role="status">{translate("catalog.loading")}</p>}
      {(actionError || products.error) && (
        <Alert type="error">
          {actionError || products.error.message}{" "}
          {products.error && (
            <button className="text-button" onClick={products.refresh}>
              {translate("common.tryAgain")}
            </button>
          )}
        </Alert>
      )}
      <div className="product-grid" aria-busy={products.loading}>
        {items.map((product) => (
          <ProductCard
            key={product.productVariantId || product.id}
            product={product}
            onAdd={addToCart}
            onBuyNow={() => onBuyNow(product.productVariantId, 1)}
            onView={() => onNavigate(routes.productPagePrefix + product.productId)}
            isAdding={addingId === product.productVariantId}
          />
        ))}
      </div>
      {!products.loading && !items.length && !products.error && (
        <div className="empty-state">{translate("catalog.noMatches")}</div>
      )}
      <Pagination
        page={page}
        hasMore={Boolean(products.data?.hasMore)}
        loading={products.loading}
        onChange={setPage}
      />
    </section>
  );
}
