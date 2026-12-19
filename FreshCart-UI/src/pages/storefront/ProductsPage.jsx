import { useState } from "react";
import { customerApi } from "../../api/customerApi";
import { ActiveFilters, FilterBar, activeFilterCount } from "../../components/catalog/FilterBar";
import { CategoryChips } from "../../components/catalog/CategoryChips";
import { ProductGrid } from "../../components/catalog/ProductGrid";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { EmptyState } from "../../components/EmptyState";
import { Icon } from "../../components/Icon";
import { Pager } from "../../components/Pager";
import { Select } from "../../components/Select";
import { apiRoutes } from "../../config/api";
import { routes } from "../../config/routes";
import { usePagedResource } from "../../hooks/usePagedResource";
import { useResource } from "../../hooks/useResource";
import { translate } from "../../translations/index.js";
import { toast } from "../../utils/toast";

// Sort choices of the storefront; the API allows name, shop, category, price and createdOn.
const productSorts = {
  name: { sort: "name", direction: "asc" },
  priceLow: { sort: "price", direction: "asc" },
  priceHigh: { sort: "price", direction: "desc" },
  newest: { sort: "createdOn", direction: "desc" },
};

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
  const [addingId, setAddingId] = useState("");
  const [order, setOrder] = useState("name");
  const categories = useResource(apiRoutes.categories, { errorPage: false });
  const query = { ...filters, ...productSorts[order], query: searchTerm, pageSize: 8, page };
  const products = usePagedResource(apiRoutes.productsPage, query, { delay: 250 });
  const items = products.data?.items || [];
  const shown = { ...filters, search: searchTerm };
  const filtered = Boolean(searchTerm) || activeFilterCount(filters) > 0;

  const updateFilters = (change) => {
    const { search, ...otherFilters } = change;
    if (typeof search === "string") onSearchChange(search);
    setFilters((current) => ({ ...current, ...otherFilters }));
    setPage(1);
  };

  const addToCart = async (product, quantity = 1) => {
    setAddingId(product.productVariantId);
    try {
      await customerApi.addCartItem(product.productVariantId, { quantity });
      toast.success(translate("store.cart.added", { name: product.name }));
    } catch {
      /* The request layer reports the failure. */
    } finally {
      setAddingId("");
    }
  };

  return (
    <section className="section catalog-page">
      <header className="page-hero">
        <div>
          <p className="eyebrow">{translate(initialShopName ? "catalog.localShop" : "catalog.market")}</p>
          <h1>{initialShopName ? translate("catalog.shopTitle", { name: initialShopName }) : translate("catalog.title")}</h1>
          <p className="muted">{translate("catalog.description")}</p>
        </div>
        {initialShopName && (
          <Button variant="secondary" size="small" onClick={() => onNavigate(routes.shops)}>
            <Icon name="arrowLeft" size={16} /> {translate("store.shops.all")}
          </Button>
        )}
      </header>
      <FilterBar filters={shown} categories={categories.data || []} onChange={updateFilters} />
      <CategoryChips
        categories={categories.data || []}
        value={filters.categoryId}
        onChange={(categoryId) => updateFilters({ categoryId })}
      />
      <Select
        prefix={translate("catalog.sortBy")}
        aria-label={translate("catalog.sortBy")}
        value={order}
        onChange={(event) => {
          setOrder(event.target.value);
          setPage(1);
        }}
        options={Object.keys(productSorts).map((key) => ({ value: key, label: translate("catalog.sort." + key) }))}
      />
      <ActiveFilters filters={shown} categories={categories.data || []} onChange={updateFilters} />
      {products.error && (
        <Alert type="error">
          {products.error.message}{" "}
          <button type="button" className="text-button" onClick={products.refresh}>
            {translate("common.tryAgain")}
          </button>
        </Alert>
      )}
      <ProductGrid
        items={items}
        loading={products.loading}
        addingId={addingId}
        onAdd={addToCart}
        onBuyNow={onBuyNow}
        onNavigate={onNavigate}
      />
      {!products.loading && !items.length && !products.error && (
        filtered ? (
          <EmptyState title={translate("common.noMatches")} hint={translate("catalog.noMatches")} icon="search">
            <Button variant="secondary" onClick={() => updateFilters({ search: "", categoryId: "", minimumPrice: "", maximumPrice: "", availableOnly: false })}>
              {translate("filter.reset")}
            </Button>
          </EmptyState>
        ) : (
          <EmptyState hint={translate("store.catalog.none")} />
        )
      )}
      <Pager
        page={page}
        hasMore={Boolean(products.data?.hasMore)}
        loading={products.loading}
        onChange={setPage}
      />
    </section>
  );
}
