import { useEffect, useState } from "react";
import { allApi } from "../../api/allApi";
import { customerApi } from "../../api/customerApi";
import { freshcartApi } from "../../api/freshcartApi";
import { Alert } from "../../components/Alert";
import { Button } from "../../components/Button";
import { ProductGrid } from "../../components/catalog/ProductGrid";
import { EmptyState } from "../../components/EmptyState";
import { Icon } from "../../components/Icon";
import { Pager } from "../../components/Pager";
import { routes } from "../../config/routes";
import { translate } from "../../translations/index.js";
import { toast } from "../../utils/toast";

export function CategoryProductsPage({ categoryId, onNavigate, onBuyNow }) {
  const [page, setPage] = useState(1),
    [hasMore, setHasMore] = useState(false),
    [revision, setRevision] = useState(0);
  const [category, setCategory] = useState(null);
  const [products, setProducts] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const [addingId, setAddingId] = useState("");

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

  useEffect(() => {
    let active = true;
    setLoading(true);
    Promise.all([
      freshcartApi.listCategories(),
      allApi.browse.products({ categoryId, page, pageSize: 8 }),
    ])
      .then(([categoryResult, productResult]) => {
        if (!active) return;
        setCategory((categoryResult.data || []).find((item) => item.id === categoryId) || null);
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
      <nav className="breadcrumb" aria-label={translate("store.breadcrumb")}>
        <button type="button" className="text-button" onClick={() => onNavigate(routes.products)}>
          <Icon name="arrowLeft" size={16} /> {translate("store.category.back")}
        </button>
      </nav>
      <header className="page-hero">
        <div>
          <p className="eyebrow">{translate("store.category.kicker")}</p>
          <h1>{category?.name || translate("store.category.title")}</h1>
          <p className="muted">{translate("store.category.description")}</p>
        </div>
      </header>
      {error && (
        <Alert type="error">
          {error}{" "}
          <button type="button" className="text-button" onClick={() => setRevision((value) => value + 1)}>
            {translate("common.tryAgain")}
          </button>
        </Alert>
      )}
      {!error && (
        <ProductGrid
          items={products}
          loading={loading}
          addingId={addingId}
          onAdd={addToCart}
          onBuyNow={onBuyNow}
          onNavigate={onNavigate}
        />
      )}
      {!loading && !error && products.length === 0 && (
        <EmptyState hint={translate("store.category.none")}>
          <Button onClick={() => onNavigate(routes.products)}>{translate("store.category.browseAll")}</Button>
        </EmptyState>
      )}
      <Pager page={page} hasMore={hasMore} loading={loading} onChange={setPage} />
    </section>
  );
}
